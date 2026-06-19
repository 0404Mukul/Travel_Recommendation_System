using System.Text.Json.Serialization;

namespace AuthAPI.DTOs
{
    public class WeatherResponseDto
    {
        // Core fields returned by OpenWeather, camelCase in JSON
        [JsonPropertyName("city")]
        public string City { get; set; } = string.Empty;

        // "temperature" is what the frontend normaliseWeatherDto reads
        [JsonPropertyName("temperature")]
        public decimal Temperature { get; set; }

        [JsonPropertyName("condition")]
        public string Condition { get; set; } = string.Empty;

        [JsonPropertyName("humidity")]
        public int Humidity { get; set; }

        [JsonPropertyName("windSpeed")]
        public decimal WindSpeed { get; set; }
    }
}
