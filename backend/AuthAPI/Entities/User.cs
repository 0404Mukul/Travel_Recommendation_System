using System;
using System.Collections.Generic;

namespace AuthAPI.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public byte[] PasswordHash { get; set; } = Array.Empty<byte>();

        public byte[] PasswordSalt { get; set; } = Array.Empty<byte>();

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        // Navigation Property
        // One User can have many Itineraries
        public ICollection<Itinerary> Itineraries
        {
            get;
            set;
        } = new List<Itinerary>();
    }
}