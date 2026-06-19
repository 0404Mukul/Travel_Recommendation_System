using System.Security.Cryptography;
using System.Text;
using AuthAPI.DTOs;

namespace AuthAPI.Services;

public class RecommendationService
{
    private readonly DestinationCatalogService _catalogService;

    public RecommendationService(DestinationCatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    public async Task<RecommendationsResponseDto> RecommendAsync(
        string destination,
        decimal budget,
        string interests,
        CancellationToken ct = default)
    {
        var catalog = await _catalogService.LoadAsync(ct);
        var interestTokens = Tokenize(interests);

        var salt = GetSeed(destination, budget, interests);
        var timeBump = Environment.TickCount;
        var rng = new Random(unchecked(salt ^ timeBump));

        var scored = new List<(Destination dest, decimal score, decimal fitScore)>();

        foreach (var dest in catalog.Destinations)
        {
            // FIX: Use word-level matching so "Rishikesh" matches catalog entry "Rishikesh"
            // Give typed destination a dominant weight (60%) so it always wins when matched.
            var destNameScore = WordSimilarity(destination, dest.Name);

            var mid = (dest.MinBudget + dest.MaxBudget) / 2m;
            var range = Math.Max(1m, dest.MaxBudget - dest.MinBudget);
            var normalized = 1m - (Math.Abs(budget - mid) / (range / 2m));
            var budgetFit = Clamp01(normalized);

            var interestScore = 0m;
            if (interestTokens.Count > 0)
            {
                foreach (var tag in dest.Interests)
                {
                    if (interestTokens.Contains(tag, StringComparer.OrdinalIgnoreCase))
                        interestScore += 1m;
                }
            }
            var interestNorm = dest.Interests.Count == 0
                ? 0m
                : interestScore / dest.Interests.Count;

            var ratingScore = dest.Rating / 5m;

            // FIX: destination name match is now 60% weight — typed city always wins
            var score = (destNameScore * 0.60m)
                      + (budgetFit        * 0.20m)
                      + (interestNorm     * 0.15m)
                      + (ratingScore      * 0.05m);

            var noise = (decimal)(rng.NextDouble() * 0.02); // tiny noise — won't override name match
            score += noise;

            scored.Add((dest, score, budgetFit));
        }

        var best = scored
            .OrderByDescending(x => x.score)
            .First();

        var destChoice = best.dest;

        var activityRanked = destChoice.Activities
            .Select(a =>
            {
                var matchCount = a.Tags.Count == 0
                    ? 0
                    : a.Tags.Count(t => interestTokens.Any(it =>
                        it.Equals(t, StringComparison.OrdinalIgnoreCase)));
                var iNorm = a.Tags.Count == 0 ? 0m : (decimal)matchCount / a.Tags.Count;
                var s = (a.Rating / 5m) * 0.55m + (best.fitScore * 0.10m) + (iNorm * 0.35m);
                return new { Activity = a, Score = s };
            })
            .OrderByDescending(x => x.Score)
            .ThenBy(_ => rng.Next())
            .ToList();

        var topActivities = activityRanked
            .Take(3)
            .Select(x => x.Activity.Name)
            .ToList();

        var hotelRanked = destChoice.Hotels
            .Select(h =>
            {
                var matchCount = h.Tags.Count == 0
                    ? 0
                    : h.Tags.Count(t => interestTokens.Any(it =>
                        it.Equals(t, StringComparison.OrdinalIgnoreCase)));
                var iNorm = h.Tags.Count == 0 ? 0m : (decimal)matchCount / h.Tags.Count;
                var perNightBudget = Math.Max(1m, budget / 7m);
                var priceFit = Clamp01(1m - (Math.Abs(h.PricePerNight - perNightBudget) /
                    Math.Max(perNightBudget, 1m)));
                var s = (h.Rating / 5m) * 0.45m + (priceFit * 0.35m) + (iNorm * 0.20m);
                return new { Hotel = h, Score = s };
            })
            .OrderByDescending(x => x.Score)
            .ThenBy(_ => rng.Next())
            .ToList();

        var topHotels = hotelRanked
            .Take(2)
            .Select(x => x.Hotel.Name)
            .ToList();

        var reasons = new List<string>();
        if (!string.IsNullOrWhiteSpace(destination))
            reasons.Add($"Best catalog match for \"{destination}\": {destChoice.Name}.");
        reasons.Add($"Budget fit score: {Math.Round(best.fitScore * 100, 0)}%.");
        if (interestTokens.Count > 0)
            reasons.Add($"Interests alignment: {ComputeInterestOverlapRatio(destChoice.Interests, interestTokens):P0}.");
        reasons.Add($"Rating: {destChoice.Rating:0.0}/5.");

        return new RecommendationsResponseDto
        {
            // FIX: Always return the user-typed destination, not the catalog name
            Destination = string.IsNullOrWhiteSpace(destination) ? destChoice.Name : destination.Trim(),
            Score = Math.Round(best.score, 4),
            EstimatedBudgetFitScore = Math.Round(best.fitScore, 4),
            WeatherSummary = null,
            TopActivities = topActivities,
            TopHotels = topHotels,
            WhyYouRecommending = reasons
        };
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private static List<string> Tokenize(string interests)
    {
        if (string.IsNullOrWhiteSpace(interests)) return new List<string>();
        return interests
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(x => x.Trim())
            .Where(x => x.Length > 0)
            .ToList();
    }

    private static decimal ComputeInterestOverlapRatio(
        List<string> destinationInterests, List<string> interestTokens)
    {
        if (destinationInterests.Count == 0) return 0m;
        var matchCount = destinationInterests.Count(t =>
            interestTokens.Any(it => it.Equals(t, StringComparison.OrdinalIgnoreCase)));
        return (decimal)matchCount / destinationInterests.Count;
    }

    private static int GetSeed(string destination, decimal budget, string interests)
    {
        using var sha = SHA256.Create();
        var raw = $"{destination}|{budget}|{interests}";
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return BitConverter.ToInt32(bytes, 0);
    }

    /// <summary>
    /// Word-level similarity: exact match = 1.0, word contained = 0.85,
    /// partial word overlap = proportional, no overlap = 0.
    /// This ensures "Rishikesh" → catalog "Rishikesh" scores 1.0,
    /// while "Rishikesh" → "Paris" scores ~0.
    /// </summary>
    private static decimal WordSimilarity(string input, string catalogName)
    {
        if (string.IsNullOrWhiteSpace(input) || string.IsNullOrWhiteSpace(catalogName))
            return 0m;

        var a = input.Trim().ToLowerInvariant();
        var b = catalogName.Trim().ToLowerInvariant();

        if (a == b) return 1m;

        // Check if either contains the other
        if (b.Contains(a) || a.Contains(b)) return 0.85m;

        // Word-token overlap
        var aWords = a.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var bWords = b.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var matched = aWords.Count(aw => bWords.Any(bw =>
            bw.Contains(aw) || aw.Contains(bw)));

        if (matched == 0) return 0m;

        return Clamp01((decimal)matched / Math.Max(aWords.Length, bWords.Length));
    }

    private static decimal Clamp01(decimal v) => v < 0 ? 0 : v > 1 ? 1 : v;
}
