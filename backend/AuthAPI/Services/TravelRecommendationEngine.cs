using System.Text.Json;
using AuthAPI.DTOs;
using AuthAPI.Services;

namespace AuthAPI.Services;

public class TravelRecommendationEngine
{
    private readonly WeatherService _weatherService;
    private readonly RecommendationService _recommendationService;
    private readonly ItineraryGeneratorService _itineraryGeneratorService;

    public TravelRecommendationEngine(
        WeatherService weatherService,
        RecommendationService recommendationService,
        ItineraryGeneratorService itineraryGeneratorService)
    {
        _weatherService = weatherService;
        _recommendationService = recommendationService;
        _itineraryGeneratorService = itineraryGeneratorService;
    }

    public async Task<(string weatherSummary, RecommendationsResponseDto recommendations, string itineraryText)>
        GenerateAsync(string destination, decimal budget, string interests, CancellationToken ct = default)
    {
        // 1) Live weather
        var weather = await _weatherService.GetWeatherAsync(destination);
        var weatherSummary = weather == null
            ? "Weather unavailable"
            : $"{weather.City}: {weather.Temperature:0.#}°C, {weather.Condition}, Humidity {weather.Humidity}%, Wind {weather.WindSpeed:0.#} kph";

        // 2) Recommendations (weighted)
        var recommendations = await _recommendationService.RecommendAsync(destination, budget, interests, ct);
        recommendations.WeatherSummary = weatherSummary;

        // 3) Dynamic itinerary generation
        var itineraryCtx = new ItineraryContext(
            Destination: destination,
            Budget: budget,
            Interests: interests,
            WeatherSummary: weatherSummary,
            Recommendations: recommendations
        );

        var itineraryText = _itineraryGeneratorService.Generate(itineraryCtx);

        return (weatherSummary, recommendations, itineraryText);
    }

    public static string SerializeRecommendations(RecommendationsResponseDto dto)
    {
        return JsonSerializer.Serialize(dto, new JsonSerializerOptions
        {
            WriteIndented = false
        });
    }
}

