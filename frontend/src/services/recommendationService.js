import api from "./api";

// ─── Itinerary (AI-powered via backend) ──────────────────────────────────────
// Maps to: POST /api/itineraries/create  [Authorize]
// The backend runs weather + recommendation + itinerary generation server-side.
export const getAiItinerary = async (data) => {
  const response = await api.post("/itineraries/create", {
    destination: data.destinationName,
    budget: data.maxBudgetPerNight ?? 0,
    interests: [
      data.isFamilyTrip ? "Family" : null,
      ...(data.interests ?? []),
    ]
      .filter(Boolean)
      .join(", "),
  });

  // Backend returns ItineraryCreateResponseDto:
  //   { itineraryId, destination, budget, interests, weatherInfo, recommendations, itinerary }
  // Shape it to what Dashboard.jsx already expects:
  //   { itinerary (string), recommendedHotels[], recommendedActivities[] }
  const dto = response.data;

  // recommendations field is a JSON string serialized by TravelRecommendationEngine
  let parsed = null;
  try {
    parsed = typeof dto.recommendations === "string"
      ? JSON.parse(dto.recommendations)
      : dto.recommendations;
  } catch {
    parsed = null;
  }

  return {
    itineraryId: dto.itineraryId,
    destination: dto.destination,
    weatherInfo: dto.weatherInfo,
    itinerary: dto.itinerary,

    // parsed from the recommendations JSON blob stored on the itinerary
    recommendedHotels: (parsed?.topHotels ?? []).map((name, i) => ({
      name,
      starRating: 4,
      pricePerNight: dto.budget ? Math.round(dto.budget) : 2000,
      amenities: "See hotel website for full amenity details",
    })),
    recommendedActivities: (parsed?.topActivities ?? []).map((name) => ({
      name,
      category: "Sightseeing",
      durationHours: 3,
      difficulty: "Easy",
    })),
  };
};

// ─── Recommendations page ─────────────────────────────────────────────────────
// Maps to: POST /api/itineraries/create  [Authorize]
// There is no separate /recommendations endpoint; we generate an itinerary and
// surface it as a recommendation card so RecommendationsPage.jsx works correctly.
export const getRecommendations = async (userId, maxBudgetPerNight = null) => {
  const response = await api.post("/itineraries/create", {
    destination: "",          // blank → backend picks best match from catalog
    budget: maxBudgetPerNight ?? 2000,
    interests: "",
  });

  const dto = response.data;

  let parsed = null;
  try {
    parsed = typeof dto.recommendations === "string"
      ? JSON.parse(dto.recommendations)
      : dto.recommendations;
  } catch {
    parsed = null;
  }

  // Normalise into the array shape RecommendationsPage.jsx expects
  const rec = {
    destinationId: dto.itineraryId,
    destinationName: dto.destination,
    type: "AI Recommended",
    averageRating: parsed?.score ? (parsed.score * 5).toFixed(1) : "4.5",
    recommendationScore: parsed?.score
      ? (parsed.score * 10).toFixed(1)
      : "7.5",
    bestTimeToVisit: "Year-round",

    weather: parseWeatherInfo(dto.weatherInfo),

    recommendedHotels: (parsed?.topHotels ?? []).map((name) => ({
      name,
      starRating: 4,
      pricePerNight: maxBudgetPerNight ?? 2000,
      amenities: "Pool · WiFi · Breakfast",
    })),

    recommendedActivities: (parsed?.topActivities ?? []).map((name) => ({
      name,
      category: "Sightseeing",
      durationHours: 3,
      difficulty: "Easy",
    })),

    explanations: parsed?.whyYouRecommending ?? [],
  };

  return { recommendations: [rec] };
};

// ─── Weather (direct) ─────────────────────────────────────────────────────────
// Maps to: GET /api/weather/{city}  (no auth)
// WeatherPage.jsx calls this via getWeatherForDestination.
// Backend returns: { city, temperature, condition, humidity, windSpeed }
// WeatherPage.jsx expects: { temperatureCelsius, forecast, bestTimeToVisit,
//   isInBestSeason, travelAdvice, suitabilityScore, recommendationSummary }
export const getWeatherForDestination = async (destinationName) => {
  const response = await api.get(
    `/weather/${encodeURIComponent(destinationName)}`
  );
  const raw = response.data;
  return normaliseWeatherDto(raw);
};

// ─── Analytics stubs ─────────────────────────────────────────────────────────
// No backend endpoints exist for these; return safe no-op responses.
export const getAnalytics = async () => ({ totalTrips: 0, popularDestinations: [] });
export const trackSelection = async () => {};

// No /hotels or /activities endpoints; use empty arrays (data comes via itinerary).
export const getHotels = async () => [];
export const getActivities = async () => [];

// ─── Helpers ──────────────────────────────────────────────────────────────────

/**
 * Map the backend WeatherResponseDto
 *   { city, temperature, condition, humidity, windSpeed }
 * to the richer shape the frontend pages expect.
 */
function normaliseWeatherDto(raw) {
  if (!raw) return null;

  const temp = raw.temperature ?? raw.temperatureCelsius ?? 0;
  const cond = raw.condition ?? "";

  // Derive a suitability score from temperature range (15–30°C ideal) + condition.
  const tempScore = Math.max(0, 1 - Math.abs(temp - 22.5) / 22.5);
  const condScore = /sun|clear|fair/i.test(cond)
    ? 1
    : /cloud|overcast/i.test(cond)
    ? 0.7
    : /rain|drizzle|shower/i.test(cond)
    ? 0.4
    : /storm|thunder/i.test(cond)
    ? 0.2
    : 0.6;
  const suitability = Math.round((tempScore * 0.6 + condScore * 0.4) * 10) / 10;

  // Best season heuristic
  const month = new Date().getMonth(); // 0-based
  const isNorthernWinter = month >= 10 || month <= 2;
  const bestTimeToVisit =
    temp > 30
      ? "Oct – Feb (cooler months)"
      : temp < 10
      ? "Apr – Sep (warmer months)"
      : "Year-round";
  const isInBestSeason =
    (temp >= 15 && temp <= 30 && condScore >= 0.6) ||
    (!isNorthernWinter && temp > 20);

  const travelAdvice =
    condScore >= 0.8
      ? "Great conditions — go explore outdoors!"
      : condScore >= 0.5
      ? "Conditions are decent; pack a light layer."
      : "Weather may be challenging — carry rain gear.";

  return {
    city: raw.city ?? "",
    temperatureCelsius: Math.round(temp * 10) / 10,
    condition: cond,
    humidity: raw.humidity ?? 0,
    windSpeed: raw.windSpeed ?? 0,

    // Extended fields expected by WeatherPage & Dashboard
    forecast: cond
      ? `${cond.charAt(0).toUpperCase() + cond.slice(1)}`
      : "Conditions unavailable",
    bestTimeToVisit,
    isInBestSeason,
    travelAdvice,
    suitabilityScore: suitability,
    recommendationSummary:
      suitability >= 0.7
        ? "Excellent time to visit!"
        : suitability >= 0.5
        ? "Decent travel conditions."
        : "Consider alternate dates for better weather.",
  };
}

/**
 * Parse the compact weatherInfo string stored on an Itinerary record back
 * into the richer DTO shape.  Format: "City: 28.4°C, clear sky, Humidity 65%, Wind 3.2 kph"
 */
function parseWeatherInfo(weatherInfo) {
  if (!weatherInfo || weatherInfo === "N/A") return null;
  try {
    const tempMatch = weatherInfo.match(/([\d.]+)°C/);
    const condMatch = weatherInfo.match(/°C,\s*([^,]+),/);
    const humMatch = weatherInfo.match(/Humidity\s+([\d]+)%/);
    const windMatch = weatherInfo.match(/Wind\s+([\d.]+)/);

    const temp = tempMatch ? parseFloat(tempMatch[1]) : 25;
    const cond = condMatch ? condMatch[1].trim() : "";
    const humidity = humMatch ? parseInt(humMatch[1]) : 0;
    const windSpeed = windMatch ? parseFloat(windMatch[1]) : 0;

    return normaliseWeatherDto({ temperature: temp, condition: cond, humidity, windSpeed });
  } catch {
    return null;
  }
}
