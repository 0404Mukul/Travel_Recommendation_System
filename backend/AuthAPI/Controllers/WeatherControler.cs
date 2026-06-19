using AuthAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace AuthAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly WeatherService _weatherService;

        public WeatherController(
            WeatherService weatherService)
        {
            _weatherService = weatherService;
        }

        [HttpGet("{city}")]
        public async Task<IActionResult> GetWeather(
            string city)
        {
            try
            {
                var weather =
                    await _weatherService
                        .GetWeatherAsync(city);

                if (weather == null)
                {
                    return NotFound(
                        "Weather data not found");
                }

                return Ok(weather);
            }
            catch (Exception ex)
            {
                return StatusCode(
                    500,
                    new
                    {
                        message =
                            "Error fetching weather data",
                        error = ex.Message
                    });
            }
        }
    }
}