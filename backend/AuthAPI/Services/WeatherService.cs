using System.Text.Json;
using AuthAPI.DTOs;

namespace AuthAPI.Services
{
    public class WeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public WeatherService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<WeatherResponseDto?> GetWeatherAsync(string city)
        {
            var apiKey = _configuration["WeatherApi:ApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey) || apiKey == "YOUR_WEATHER_API_KEY")
                throw new WeatherApiException(
                    "Weather API key is missing. Set WeatherApi:ApiKey in appsettings.json or provide env var WeatherApi__ApiKey.");

            if (string.IsNullOrWhiteSpace(city))
                return null;

            // OpenWeather (Current Weather)
            // API key is still read from WeatherApi:ApiKey to avoid frontend/config changes.
            // Uses city name: q={city}.
            var url =
                $"https://api.openweathermap.org/data/2.5/weather?appid={apiKey}&q={Uri.EscapeDataString(city)}&units=metric";


            using var response =
                await _httpClient.GetAsync(url);

            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                // WeatherAPI returns JSON error object.
                throw new WeatherApiException(
                    $"Weather API request failed (HTTP {(int)response.StatusCode}). Response: {json}");
            }

            using var doc = JsonDocument.Parse(json);

            // OpenWeather response schema (roughly):
            // {
            //   "name": "London",
            //   "main": { "temp": 280.32, "humidity": 81 },
            //   "weather": [ { "description": "light rain", ... } ],
            //   "wind": { "speed": 4.12 }
            // }

            var root = doc.RootElement;

            // Safely parse OpenWeather fields (missing fields -> defaults)
            root.TryGetProperty("name", out var nameEl);

            decimal temperature = 0m;
            int humidity = 0;
            decimal windSpeed = 0m;
            string condition = "";

            if (root.TryGetProperty("main", out var mainEl))
            {
                if (mainEl.TryGetProperty("temp", out var tempEl) && tempEl.TryGetDecimal(out var t))
                    temperature = t;

                if (mainEl.TryGetProperty("humidity", out var humEl) && humEl.TryGetInt32(out var h))
                    humidity = h;
            }

            if (root.TryGetProperty("wind", out var windEl))
            {
                if (windEl.TryGetProperty("speed", out var speedEl) && speedEl.TryGetDecimal(out var ws))
                    windSpeed = ws;
            }

            if (root.TryGetProperty("weather", out var weatherEl) &&
                weatherEl.ValueKind == JsonValueKind.Array &&
                weatherEl.GetArrayLength() > 0)
            {
                var first = weatherEl[0];
                if (first.TryGetProperty("description", out var descEl))
                    condition = descEl.GetString() ?? "";
            }

            return new WeatherResponseDto
            {
                City = nameEl.GetString() ?? "",
                Temperature = temperature,
                Condition = condition,
                Humidity = humidity,
                WindSpeed = windSpeed
            };
        }
    }
}