using System.Text.Json.Serialization;

namespace AuthAPI.DTOs;

public class RecommendationsResponseDto
{
    public required string Destination { get; set; }
    public required decimal Score { get; set; }
    public required decimal EstimatedBudgetFitScore { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? WeatherSummary { get; set; }

    public required List<string> TopActivities { get; set; }
    public required List<string> TopHotels { get; set; }

    public required List<string> WhyYouRecommending { get; set; }
}

