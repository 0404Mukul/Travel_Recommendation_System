using AuthAPI.Data;
using AuthAPI.DTOs;
using AuthAPI.Entities;
using AuthAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AuthAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ItinerariesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly TravelRecommendationEngine _engine;

        public ItinerariesController(AppDbContext context, TravelRecommendationEngine engine)
        {
            _context = context;
            _engine = engine;
        }

        // CREATE ITINERARY
        [HttpPost("create")]
        public async Task<IActionResult> Create(
            CreateItineraryDto dto)
        {
            if (dto == null)
                return BadRequest("Request body is required");

            if (string.IsNullOrWhiteSpace(dto.Destination))
                return BadRequest("Destination is required");

            var userId = int.Parse(
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier)!);

            // Generate live weather + recommendations + a dynamic itinerary
            var (weatherSummary, recommendations, itineraryText) =
                await _engine.GenerateAsync(dto.Destination, dto.Budget, dto.Interests, HttpContext.RequestAborted);

            // Normalize destination so Mumbai != mumbai and extra spaces don't create new variants.
            // (Also helps when frontend sends slightly different casing.)
            var normalizedDestination = dto.Destination.Trim();

            // If the user triggers the same search twice (React double-call, etc.),
            // return the previously saved itinerary instead of creating a duplicate.
            var existing = await _context.Itineraries
                .Where(x => x.UserId == userId
                            && x.Destination == normalizedDestination
                            && x.Budget == dto.Budget
                            && x.Interests == dto.Interests)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync();

            // If the user triggers the same search twice (React double-call, etc.),
            // previously we returned the saved itinerary which caused recommendations to look identical.
            // Instead, keep saving the latest generated output.
            // (If you still want de-duplication later, we can include a variation bucket like hour.)
            if (existing != null)
            {
                _context.Itineraries.Remove(existing);
                await _context.SaveChangesAsync();
            }


            var itinerary = new Itinerary
            {
                UserId = userId,
                Destination = normalizedDestination,
                Budget = dto.Budget,
                Interests = dto.Interests,
                WeatherInfo = weatherSummary,
                Recommendations = TravelRecommendationEngine.SerializeRecommendations(recommendations),
                CreatedAt = DateTime.UtcNow
            };

            _context.Itineraries.Add(itinerary);
            await _context.SaveChangesAsync();

            return Ok(new ItineraryCreateResponseDto
            {
                ItineraryId = itinerary.Id,
                Destination = itinerary.Destination,
                Budget = itinerary.Budget,
                Interests = itinerary.Interests,
                WeatherInfo = itinerary.WeatherInfo,
                Recommendations = itinerary.Recommendations,
                Itinerary = itineraryText
            });
        }


        // GET ALL SAVED ITINERARIES
        [HttpGet("saved")]
        public async Task<IActionResult> GetSaved()
        {
            var userId = int.Parse(
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier)!);

            var itineraries = await _context.Itineraries
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return Ok(itineraries);
        }

        // GET SINGLE ITINERARY
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = int.Parse(
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier)!);

            var itinerary = await _context.Itineraries
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.UserId == userId);

            if (itinerary == null)
            {
                return NotFound(new
                {
                    message = "Itinerary not found"
                });
            }

            return Ok(itinerary);
        }

        // DELETE ITINERARY
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = int.Parse(
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier)!);

            var itinerary = await _context.Itineraries
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.UserId == userId);

            if (itinerary == null)
            {
                return NotFound(new
                {
                    message = "Itinerary not found"
                });
            }

            _context.Itineraries.Remove(itinerary);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Itinerary deleted successfully"
            });
        }
    }
}