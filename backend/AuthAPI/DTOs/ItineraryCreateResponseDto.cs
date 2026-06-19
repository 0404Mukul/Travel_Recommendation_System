namespace AuthAPI.DTOs;

public class ItineraryCreateResponseDto
{
    public required int ItineraryId { get; set; }
    public required string Destination { get; set; }
    public required decimal Budget { get; set; }
    public required string Interests { get; set; }

    public required string WeatherInfo { get; set; }
    public required string Recommendations { get; set; }
    public required string Itinerary { get; set; }
}

