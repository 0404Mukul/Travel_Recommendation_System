namespace AuthAPI.DTOs;

public class ItineraryGenerationResultDto
{
    public required string Destination { get; set; }
    public required decimal Budget { get; set; }
    public required string Interests { get; set; }

    public required string WeatherInfo { get; set; }
    public required string Recommendations { get; set; }

    // Used only for debugging / frontend display if needed
    public string? GeneratedAt { get; set; }
}

