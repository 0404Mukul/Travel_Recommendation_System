using AuthAPI.Data;
using AuthAPI.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShareController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ShareController(AppDbContext context)
        {
            _context = context;
        }

        // Generate Share Link
        [Authorize]
        [HttpPost("{itineraryId}")]
        public async Task<IActionResult> CreateShareLink(
            int itineraryId)
        {
            var itinerary =
                await _context.Itineraries
                    .FirstOrDefaultAsync(
                        x => x.Id == itineraryId);

            if (itinerary == null)
            {
                return NotFound(
                    "Itinerary not found");
            }

            var token =
                Guid.NewGuid()
                    .ToString()
                    .Replace("-", "");

            var shareLink = new SharedLink
            {
                ItineraryId = itineraryId,
                PublicToken = token
            };

            _context.SharedLinks.Add(
                shareLink);

            await _context.SaveChangesAsync();

            var frontendOrigin = Request.Host.Host == "localhost"
                ? "http://localhost:3000"
                : $"{Request.Scheme}://{Request.Host.Host}";

            return Ok(new
            {
                ShareUrl = $"{frontendOrigin}/share/{token}"
            });
        }

        // Public Endpoint
        [AllowAnonymous]
        [HttpGet("{token}")]
        public async Task<IActionResult> GetSharedItinerary(string token)
        {
            var sharedLink = await _context.SharedLinks
                .Include(x => x.Itinerary)
                .FirstOrDefaultAsync(x => x.PublicToken == token);

            if (sharedLink == null)
                return NotFound("Shared itinerary not found");

            var it = sharedLink.Itinerary;

            // Use ItineraryText if available, otherwise fall back to Recommendations
            var itineraryText = string.IsNullOrWhiteSpace(it.ItineraryText)
                ? it.Recommendations
                : it.ItineraryText;

            return Ok(new
            {
                it.Id,
                it.Destination,
                it.Budget,
                it.Interests,
                it.WeatherInfo,
                ItineraryText = itineraryText,
                it.CreatedAt
            });
        }
    }
}