using System.ComponentModel.DataAnnotations;

namespace AuthAPI.Entities
{
    public class Itinerary
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required]
        public string Destination { get; set; }
            = string.Empty;

        public decimal Budget { get; set; }

        public string Interests { get; set; }
            = string.Empty;

        public string WeatherInfo { get; set; }
            = string.Empty;

        public string Recommendations { get; set; }
            = string.Empty;
        public string? ItineraryText { get; set; } = null;

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        // Navigation Property
        public User User { get; set; }
            = null!;

        // Share Links Navigation
        public ICollection<SharedLink> SharedLinks
        {
            get;
            set;
        } = new List<SharedLink>();
    }
}