using System.Text;
using AuthAPI.DTOs;
using AuthAPI.Services;

namespace AuthAPI.Services;

public class ItineraryGeneratorService
{
    public string Generate(ItineraryContext ctx, int seedBump = 0)
    {
        var seed = GetSeed(ctx.Destination, ctx.Budget, ctx.Interests, ctx.WeatherSummary, seedBump);
        var rng = new Random(seed);

        var weather = ctx.WeatherSummary?.ToLowerInvariant() ?? "";

        var days = 3;
        var sb = new StringBuilder();

        // FIX: Always show the user-typed destination, not the catalog match
        sb.AppendLine($"Destination: {ctx.Destination}");
        sb.AppendLine($"Estimated budget: {Math.Round(ctx.Budget)}");
        sb.AppendLine($"Interests: {ctx.Interests}");
        if (!string.IsNullOrWhiteSpace(ctx.WeatherSummary))
            sb.AppendLine($"Weather: {ctx.WeatherSummary}");
        sb.AppendLine();

        var activities = ctx.Recommendations.TopActivities.ToList();
        var hotels = ctx.Recommendations.TopHotels.ToList();

        if (activities.Count == 0)
            activities = new List<string> { $"{ctx.Destination} City Highlights" };

        if (weather.Contains("rain") || weather.Contains("shower"))
        {
            // Keep indoor-friendly order
        }
        else if (weather.Contains("sun") || weather.Contains("clear"))
        {
            if (activities.Count >= 3)
            {
                var a = activities[0];
                activities[0] = activities[2];
                activities[2] = a;
            }
        }
        else
        {
            if (activities.Count >= 3 && rng.NextDouble() < 0.5)
            {
                var i = rng.Next(activities.Count);
                var j = rng.Next(activities.Count);
                (activities[i], activities[j]) = (activities[j], activities[i]);
            }
        }

        for (var d = 1; d <= days; d++)
        {
            sb.AppendLine($"Day {d}");

            var hotel = hotels.Count > 0 ? hotels[Math.Min(d - 1, hotels.Count - 1)] : "";
            if (!string.IsNullOrWhiteSpace(hotel))
                sb.AppendLine($"Stay: {hotel}");

            var idx1 = (d - 1) % activities.Count;
            var idx2 = d % activities.Count;

            var act1 = activities[idx1];
            var act2 = activities.Count > 1 && idx2 != idx1
                ? activities[idx2]
                : activities[(idx1 + 1) % activities.Count];

            if (rng.NextDouble() < 0.5)
            {
                sb.AppendLine($"- Morning: {act1}");
                sb.AppendLine($"- Evening: {act2}");
            }
            else
            {
                sb.AppendLine($"- Afternoon: {act1}");
                sb.AppendLine($"- Night: {act2}");
            }

            sb.AppendLine();
        }

        sb.AppendLine("Tip: Book your top activity early for best availability.");
        return sb.ToString().Trim();
    }

    private static int GetSeed(string destination, decimal budget, string interests, string? weatherSummary, int seedBump)
    {
        var raw = $"{destination}|{budget}|{interests}|{weatherSummary}|{seedBump}";
        return raw.GetHashCode();
    }
}

public record ItineraryContext
(
    string Destination,
    decimal Budget,
    string Interests,
    string? WeatherSummary,
    AuthAPI.DTOs.RecommendationsResponseDto Recommendations
);
