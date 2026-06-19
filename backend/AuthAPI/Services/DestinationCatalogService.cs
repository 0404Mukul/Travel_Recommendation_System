using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace AuthAPI.Services;

public class DestinationCatalog
{
    public required List<Destination> Destinations { get; init; }
}

public class Destination
{
    public required string Name { get; init; }
    public required decimal MinBudget { get; init; }
    public required decimal MaxBudget { get; init; }
    public required List<string> Interests { get; init; }
    public required decimal Rating { get; init; }
    public required List<Activity> Activities { get; init; }
    public required List<Hotel> Hotels { get; init; }
}

public class Activity
{
    public required string Name { get; init; }
    public required List<string> Tags { get; init; }
    public required decimal Rating { get; init; }
}

public class Hotel
{
    public required string Name { get; init; }
    public required decimal PricePerNight { get; init; }
    public required List<string> Tags { get; init; }
    public required decimal Rating { get; init; }
}

public class DestinationCatalogService
{
    private readonly ILogger<DestinationCatalogService> _logger;
    private readonly IConfiguration _configuration;

    public DestinationCatalogService(
        ILogger<DestinationCatalogService> logger,
        IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    public async Task<DestinationCatalog> LoadAsync(CancellationToken ct = default)
    {
        var datasetPath = _configuration["TravelDataset:Path"];
        if (!string.IsNullOrWhiteSpace(datasetPath) && File.Exists(datasetPath))
        {
            try
            {
                var json = await File.ReadAllTextAsync(datasetPath, ct);
                var catalog = JsonSerializer.Deserialize<DestinationCatalog>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (catalog?.Destinations?.Count > 0)
                {
                    _logger.LogInformation("Loaded travel dataset from {Path} ({Count} destinations)",
                        datasetPath, catalog.Destinations.Count);
                    return catalog;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load travel dataset from {Path}; using fallback", datasetPath);
            }
        }

        _logger.LogWarning("Travel dataset not found. Using built-in catalog.");
        return new DestinationCatalog { Destinations = GetFallback() };
    }

    private static List<Destination> GetFallback() => new()
    {
        // ── India ─────────────────────────────────────────────────────────────
        new()
        {
            Name = "Rishikesh",
            MinBudget = 500, MaxBudget = 3000,
            Interests = new() { "adventure", "nature", "wellness", "spiritual" },
            Rating = 4.7m,
            Activities = new()
            {
                new() { Name = "Rafting on the Ganges",          Tags = new(){"adventure","nature"}, Rating = 4.8m },
                new() { Name = "Bungee Jump at Mohanchatti",      Tags = new(){"adventure"},          Rating = 4.7m },
                new() { Name = "Yoga & Meditation at Parmarth",   Tags = new(){"wellness","spiritual"},Rating = 4.6m },
                new() { Name = "Laxman Jhula Sunset Walk",        Tags = new(){"nature","spiritual"},  Rating = 4.5m },
                new() { Name = "Beatles Ashram Heritage Visit",   Tags = new(){"culture","spiritual"}, Rating = 4.4m }
            },
            Hotels = new()
            {
                new() { Name = "Atali Ganga Riverside Resort", PricePerNight = 3500,
                    Tags = new(){"adventure","nature"}, Rating = 4.7m },
                new() { Name = "Taj Rishikesh Resort & Spa",   PricePerNight = 8000,
                    Tags = new(){"wellness","luxury"},  Rating = 4.8m },
                new() { Name = "Zostel Rishikesh",             PricePerNight = 600,
                    Tags = new(){"adventure","budget"}, Rating = 4.3m }
            }
        },
        new()
        {
            Name = "Goa",
            MinBudget = 800, MaxBudget = 8000,
            Interests = new() { "beach", "food", "nightlife", "culture" },
            Rating = 4.6m,
            Activities = new()
            {
                new() { Name = "Calangute & Baga Beach Sunrise",  Tags = new(){"beach"},              Rating = 4.6m },
                new() { Name = "Old Goa Portuguese Churches Tour",Tags = new(){"culture","history"},   Rating = 4.5m },
                new() { Name = "Dudhsagar Waterfall Trek",        Tags = new(){"nature","adventure"},  Rating = 4.7m },
                new() { Name = "Night Market at Arpora",          Tags = new(){"food","nightlife"},    Rating = 4.4m },
                new() { Name = "Spice Plantation Tour",           Tags = new(){"nature","food"},       Rating = 4.3m }
            },
            Hotels = new()
            {
                new() { Name = "Taj Exotica Resort Goa",    PricePerNight = 12000,
                    Tags = new(){"beach","luxury"},       Rating = 4.8m },
                new() { Name = "Pousada Tauma Boutique",    PricePerNight = 4500,
                    Tags = new(){"culture","food"},       Rating = 4.5m },
                new() { Name = "Backpacker Panda Panaji",   PricePerNight = 700,
                    Tags = new(){"budget","nightlife"},   Rating = 4.2m }
            }
        },
        new()
        {
            Name = "Jaipur",
            MinBudget = 700, MaxBudget = 6000,
            Interests = new() { "culture", "history", "food", "art" },
            Rating = 4.6m,
            Activities = new()
            {
                new() { Name = "Amber Fort Elephant Ride",         Tags = new(){"history","culture"},  Rating = 4.7m },
                new() { Name = "City Palace & Jantar Mantar Tour", Tags = new(){"history","art"},       Rating = 4.6m },
                new() { Name = "Hawa Mahal Sunrise Photography",   Tags = new(){"culture","art"},       Rating = 4.5m },
                new() { Name = "Johari Bazaar Street Food Walk",   Tags = new(){"food","culture"},      Rating = 4.4m },
                new() { Name = "Nahargarh Fort Sundowner",         Tags = new(){"history","romance"},   Rating = 4.5m }
            },
            Hotels = new()
            {
                new() { Name = "Rambagh Palace",              PricePerNight = 15000,
                    Tags = new(){"luxury","history"},     Rating = 4.9m },
                new() { Name = "Samode Haveli",               PricePerNight = 6000,
                    Tags = new(){"culture","art"},        Rating = 4.6m },
                new() { Name = "Moustache Jaipur Hostel",     PricePerNight = 800,
                    Tags = new(){"budget","culture"},     Rating = 4.3m }
            }
        },
        new()
        {
            Name = "Mumbai",
            MinBudget = 1000, MaxBudget = 10000,
            Interests = new() { "food", "culture", "nightlife", "history" },
            Rating = 4.5m,
            Activities = new()
            {
                new() { Name = "Gateway of India & Ferry to Elephanta", Tags = new(){"history","culture"},  Rating = 4.6m },
                new() { Name = "Dharavi Street Art Walk",               Tags = new(){"culture","food"},      Rating = 4.4m },
                new() { Name = "Marine Drive Sunset",                   Tags = new(){"romance","culture"},   Rating = 4.5m },
                new() { Name = "Juhu Beach Street Food Trail",          Tags = new(){"food","nightlife"},    Rating = 4.3m },
                new() { Name = "Bollywood Studio Tour",                 Tags = new(){"culture","nightlife"}, Rating = 4.2m }
            },
            Hotels = new()
            {
                new() { Name = "The Taj Mahal Palace",       PricePerNight = 18000,
                    Tags = new(){"luxury","history"},    Rating = 4.9m },
                new() { Name = "ITC Maratha",                PricePerNight = 8000,
                    Tags = new(){"food","culture"},      Rating = 4.6m },
                new() { Name = "Abode Bombay Boutique",      PricePerNight = 3500,
                    Tags = new(){"culture","nightlife"}, Rating = 4.4m }
            }
        },
        new()
        {
            Name = "Manali",
            MinBudget = 600, MaxBudget = 5000,
            Interests = new() { "adventure", "nature", "romance", "snow" },
            Rating = 4.6m,
            Activities = new()
            {
                new() { Name = "Rohtang Pass Snow Experience",  Tags = new(){"adventure","snow"},    Rating = 4.7m },
                new() { Name = "Solang Valley Skiing",          Tags = new(){"adventure","snow"},    Rating = 4.8m },
                new() { Name = "Old Manali Café Hop",           Tags = new(){"food","romance"},      Rating = 4.3m },
                new() { Name = "Hadimba Temple Forest Walk",    Tags = new(){"nature","culture"},    Rating = 4.4m },
                new() { Name = "Beas River Camping",            Tags = new(){"adventure","nature"},  Rating = 4.5m }
            },
            Hotels = new()
            {
                new() { Name = "Span Resort & Spa",         PricePerNight = 6000,
                    Tags = new(){"nature","romance"},   Rating = 4.6m },
                new() { Name = "Zostel Manali",             PricePerNight = 700,
                    Tags = new(){"adventure","budget"}, Rating = 4.3m },
                new() { Name = "Apple Country Resort",      PricePerNight = 2500,
                    Tags = new(){"nature","snow"},      Rating = 4.4m }
            }
        },
        new()
        {
            Name = "Varanasi",
            MinBudget = 500, MaxBudget = 4000,
            Interests = new() { "spiritual", "culture", "history", "food" },
            Rating = 4.5m,
            Activities = new()
            {
                new() { Name = "Dashashwamedh Ghat Ganga Aarti",Tags = new(){"spiritual","culture"}, Rating = 4.9m },
                new() { Name = "Boat Ride at Sunrise",           Tags = new(){"spiritual","nature"},  Rating = 4.7m },
                new() { Name = "Kashi Vishwanath Temple Visit",  Tags = new(){"spiritual","history"}, Rating = 4.6m },
                new() { Name = "Sarnath Buddhist Tour",          Tags = new(){"history","culture"},   Rating = 4.5m },
                new() { Name = "Baati Chokha Food Trail",        Tags = new(){"food","culture"},      Rating = 4.4m }
            },
            Hotels = new()
            {
                new() { Name = "Brijrama Palace",          PricePerNight = 7000,
                    Tags = new(){"luxury","spiritual"}, Rating = 4.7m },
                new() { Name = "Ganges View Guesthouse",   PricePerNight = 1200,
                    Tags = new(){"spiritual","culture"},Rating = 4.4m },
                new() { Name = "Stops Hostel Varanasi",    PricePerNight = 600,
                    Tags = new(){"budget","culture"},   Rating = 4.2m }
            }
        },
        new()
        {
            Name = "Kerala",
            MinBudget = 1000, MaxBudget = 7000,
            Interests = new() { "nature", "wellness", "food", "culture" },
            Rating = 4.7m,
            Activities = new()
            {
                new() { Name = "Alleppey Houseboat Backwaters",  Tags = new(){"nature","romance"},   Rating = 4.8m },
                new() { Name = "Munnar Tea Plantation Trek",     Tags = new(){"nature","adventure"}, Rating = 4.6m },
                new() { Name = "Ayurvedic Panchakarma Retreat",  Tags = new(){"wellness"},           Rating = 4.7m },
                new() { Name = "Kathakali Dance Performance",    Tags = new(){"culture","art"},      Rating = 4.5m },
                new() { Name = "Fort Kochi Heritage Walk",       Tags = new(){"history","culture"},  Rating = 4.4m }
            },
            Hotels = new()
            {
                new() { Name = "CGH Earth Coconut Lagoon",   PricePerNight = 9000,
                    Tags = new(){"nature","wellness"},  Rating = 4.8m },
                new() { Name = "Fragrant Nature Backwaters", PricePerNight = 4500,
                    Tags = new(){"nature","romance"},   Rating = 4.5m },
                new() { Name = "Zostel Kochi",               PricePerNight = 700,
                    Tags = new(){"budget","culture"},   Rating = 4.2m }
            }
        },
        new()
        {
            Name = "Agra",
            MinBudget = 600, MaxBudget = 5000,
            Interests = new() { "history", "culture", "art", "romance" },
            Rating = 4.5m,
            Activities = new()
            {
                new() { Name = "Taj Mahal Sunrise Visit",     Tags = new(){"romance","history"},  Rating = 4.9m },
                new() { Name = "Agra Fort Guided Tour",       Tags = new(){"history","culture"},  Rating = 4.6m },
                new() { Name = "Fatehpur Sikri Day Trip",     Tags = new(){"history","art"},      Rating = 4.5m },
                new() { Name = "Mehtab Bagh Moonlight Walk",  Tags = new(){"romance","nature"},   Rating = 4.4m },
                new() { Name = "Petha & Street Food Walk",    Tags = new(){"food","culture"},     Rating = 4.3m }
            },
            Hotels = new()
            {
                new() { Name = "The Oberoi Amarvilas",    PricePerNight = 25000,
                    Tags = new(){"luxury","romance"},  Rating = 4.9m },
                new() { Name = "Trident Agra",           PricePerNight = 6000,
                    Tags = new(){"history","culture"}, Rating = 4.5m },
                new() { Name = "Hotel Kamal",            PricePerNight = 1000,
                    Tags = new(){"budget","culture"},  Rating = 4.1m }
            }
        },

        // ── International ─────────────────────────────────────────────────────
        new()
        {
            Name = "Paris",
            MinBudget = 8000, MaxBudget = 30000,
            Interests = new() { "culture", "food", "romance", "art" },
            Rating = 4.8m,
            Activities = new()
            {
                new() { Name = "Louvre & Tuileries Gardens",   Tags = new(){"art","culture"},   Rating = 4.7m },
                new() { Name = "Seine Evening Cruise",         Tags = new(){"romance","food"},  Rating = 4.6m },
                new() { Name = "Montmartre Walking Tour",      Tags = new(){"culture","art"},   Rating = 4.5m },
                new() { Name = "Eiffel Tower Sunset Visit",    Tags = new(){"romance"},         Rating = 4.8m },
                new() { Name = "Versailles Palace Day Trip",   Tags = new(){"history","art"},   Rating = 4.6m }
            },
            Hotels = new()
            {
                new() { Name = "Boutique Central Hotel Paris", PricePerNight = 12000,
                    Tags = new(){"romance","walkable"},  Rating = 4.6m },
                new() { Name = "Canal-side Stay Paris",        PricePerNight = 14000,
                    Tags = new(){"culture","food"},      Rating = 4.4m },
                new() { Name = "Generator Paris Hostel",       PricePerNight = 2500,
                    Tags = new(){"budget","culture"},    Rating = 4.2m }
            }
        },
        new()
        {
            Name = "Tokyo",
            MinBudget = 7000, MaxBudget = 35000,
            Interests = new() { "food", "culture", "nightlife", "shopping" },
            Rating = 4.7m,
            Activities = new()
            {
                new() { Name = "Asakusa & Senso-ji Temple",    Tags = new(){"culture","history"}, Rating = 4.6m },
                new() { Name = "Shibuya Crossing Night Walk",  Tags = new(){"nightlife"},         Rating = 4.5m },
                new() { Name = "Tsukiji Outer Market Food Tour",Tags = new(){"food"},             Rating = 4.7m },
                new() { Name = "teamLab Borderless",           Tags = new(){"art","culture"},     Rating = 4.8m },
                new() { Name = "Harajuku & Takeshita Street",  Tags = new(){"shopping","culture"},Rating = 4.4m }
            },
            Hotels = new()
            {
                new() { Name = "Shinjuku City Hotel",     PricePerNight = 13000,
                    Tags = new(){"nightlife","shopping"}, Rating = 4.5m },
                new() { Name = "Aman Tokyo",              PricePerNight = 45000,
                    Tags = new(){"luxury","culture"},     Rating = 4.9m },
                new() { Name = "Khaosan Tokyo Hostel",    PricePerNight = 2000,
                    Tags = new(){"budget","culture"},     Rating = 4.2m }
            }
        },
        new()
        {
            Name = "Bali",
            MinBudget = 3000, MaxBudget = 20000,
            Interests = new() { "beach", "wellness", "culture", "nature" },
            Rating = 4.7m,
            Activities = new()
            {
                new() { Name = "Ubud Rice Terrace Sunrise Walk",  Tags = new(){"nature","culture"}, Rating = 4.7m },
                new() { Name = "Tanah Lot Sunset Temple",         Tags = new(){"culture","romance"},Rating = 4.6m },
                new() { Name = "Seminyak Beach Club Day",         Tags = new(){"beach","food"},     Rating = 4.5m },
                new() { Name = "Mount Batur Volcano Hike",        Tags = new(){"adventure","nature"},Rating = 4.7m },
                new() { Name = "Traditional Balinese Spa",        Tags = new(){"wellness"},         Rating = 4.8m }
            },
            Hotels = new()
            {
                new() { Name = "Four Seasons Jimbaran Bay",   PricePerNight = 30000,
                    Tags = new(){"beach","luxury"},       Rating = 4.9m },
                new() { Name = "Komaneka at Bisma Ubud",      PricePerNight = 12000,
                    Tags = new(){"nature","wellness"},    Rating = 4.7m },
                new() { Name = "Puri Garden Hostel Ubud",     PricePerNight = 1200,
                    Tags = new(){"budget","culture"},     Rating = 4.3m }
            }
        },
        new()
        {
            Name = "Dubai",
            MinBudget = 5000, MaxBudget = 50000,
            Interests = new() { "luxury", "shopping", "food", "adventure" },
            Rating = 4.6m,
            Activities = new()
            {
                new() { Name = "Burj Khalifa At The Top",       Tags = new(){"luxury","culture"},  Rating = 4.7m },
                new() { Name = "Desert Safari & BBQ",           Tags = new(){"adventure","food"},  Rating = 4.8m },
                new() { Name = "Dubai Mall & Fountain Show",    Tags = new(){"shopping","culture"},Rating = 4.5m },
                new() { Name = "Dubai Creek Heritage Walk",     Tags = new(){"history","culture"}, Rating = 4.4m },
                new() { Name = "Skydiving over Palm Jumeirah",  Tags = new(){"adventure"},         Rating = 4.9m }
            },
            Hotels = new()
            {
                new() { Name = "Burj Al Arab Jumeirah",    PricePerNight = 80000,
                    Tags = new(){"luxury","beach"},     Rating = 4.9m },
                new() { Name = "JW Marriott Marquis",      PricePerNight = 15000,
                    Tags = new(){"luxury","food"},      Rating = 4.7m },
                new() { Name = "Premier Inn Dubai",        PricePerNight = 4000,
                    Tags = new(){"budget","shopping"},  Rating = 4.2m }
            }
        },
        new()
        {
            Name = "Barcelona",
            MinBudget = 6000, MaxBudget = 25000,
            Interests = new() { "art", "food", "beach", "culture" },
            Rating = 4.6m,
            Activities = new()
            {
                new() { Name = "Sagrada Familia Visit",       Tags = new(){"art","culture"},   Rating = 4.8m },
                new() { Name = "Gothic Quarter Tapas Tour",   Tags = new(){"food","culture"},  Rating = 4.6m },
                new() { Name = "Barceloneta Beach Morning",   Tags = new(){"beach","romance"}, Rating = 4.5m },
                new() { Name = "Park Güell Gaudí Walk",       Tags = new(){"art","nature"},    Rating = 4.7m },
                new() { Name = "La Boqueria Market",          Tags = new(){"food"},            Rating = 4.5m }
            },
            Hotels = new()
            {
                new() { Name = "Mandarin Oriental Barcelona", PricePerNight = 20000,
                    Tags = new(){"luxury","food"},       Rating = 4.8m },
                new() { Name = "Eixample Modern Hotel",       PricePerNight = 8000,
                    Tags = new(){"culture","walkable"},  Rating = 4.4m },
                new() { Name = "Generator Barcelona Hostel",  PricePerNight = 2000,
                    Tags = new(){"budget","nightlife"},  Rating = 4.2m }
            }
        },
        new()
        {
            Name = "New York",
            MinBudget = 8000, MaxBudget = 40000,
            Interests = new() { "food", "culture", "nightlife", "shopping" },
            Rating = 4.7m,
            Activities = new()
            {
                new() { Name = "Broadway Night Show",           Tags = new(){"nightlife","culture"}, Rating = 4.7m },
                new() { Name = "Brooklyn Bridge & DUMBO Tour",  Tags = new(){"culture","history"},   Rating = 4.5m },
                new() { Name = "Central Park Morning Stroll",   Tags = new(){"nature","romance"},    Rating = 4.6m },
                new() { Name = "Chelsea Food Market",           Tags = new(){"food"},                Rating = 4.4m },
                new() { Name = "MoMA Art Museum",               Tags = new(){"art","culture"},       Rating = 4.6m }
            },
            Hotels = new()
            {
                new() { Name = "The Plaza Hotel",          PricePerNight = 35000,
                    Tags = new(){"luxury","culture"},   Rating = 4.8m },
                new() { Name = "Midtown Arts Hotel NYC",   PricePerNight = 12000,
                    Tags = new(){"culture","nightlife"},Rating = 4.5m },
                new() { Name = "HI NYC Hostel",            PricePerNight = 3500,
                    Tags = new(){"budget","culture"},   Rating = 4.1m }
            }
        }
    };
}
