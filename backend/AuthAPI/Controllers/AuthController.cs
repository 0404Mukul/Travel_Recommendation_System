using Microsoft.AspNetCore.Mvc;
using AuthAPI.Data;
using AuthAPI.Entities;
using AuthAPI.DTOs;
using Microsoft.EntityFrameworkCore;
using AuthAPI.Helpers;
using Microsoft.AspNetCore.Authorization;

namespace AuthAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(
            AppDbContext context,
            IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(
            [FromBody] RegisterDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("Email and password are required");

            var normalizedEmail = dto.Email.Trim().ToLower();

            var userExists = await _context.Users
                .AnyAsync(x => x.Email == normalizedEmail);

            if (userExists)
                return BadRequest("Email already exists");

            PasswordHelper.CreatePasswordHash(
                dto.Password,
                out byte[] passwordHash,
                out byte[] passwordSalt);

            var user = new User
            {
                Name = dto.Name?.Trim() ?? "",
                Email = normalizedEmail,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "User registered successfully" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("Email and password are required");

            var normalizedEmail = dto.Email.Trim().ToLower();

            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == normalizedEmail);

            if (user == null)
                return Unauthorized(new { message = "Invalid email or password" });

            var isValid = PasswordHelper.VerifyPasswordHash(
                dto.Password,
                user.PasswordHash,
                user.PasswordSalt);

            if (!isValid)
                return Unauthorized(new { message = "Invalid email or password" });

            var token = JwtHelper.GenerateToken(user, _configuration);

            return Ok(new
            {
                token,
                user.Id,
                user.Name,
                user.Email
            });
        }

        [Authorize]
        [HttpGet("profile")]
        public IActionResult Profile()
        {
            return Ok(new
            {
                message = "Protected Route Accessed",
                user = User.Identity?.Name
            });
        }
    }
}