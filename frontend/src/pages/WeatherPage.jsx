import { useState } from "react";
import Navbar from "../components/Navbar";
import { getWeatherForDestination } from "../services/recommendationService";
import "../styles/dashboard.css";

function WeatherPage() {
  const [city, setCity] = useState("");
  const [weather, setWeather] = useState(null);
  const [loading, setLoading] = useState(false);

  const handleSearch = async () => {
    if (!city.trim()) return;
    try {
      setLoading(true);
      const data = await getWeatherForDestination(city);
      setWeather(data);
    } catch {
      alert("Could not fetch weather. Try a different destination name.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="dashboard-layout">
      <Navbar />
      <div className="main-content">
        <div className="welcome-banner">
          <h2>🌤 Weather Insights</h2>
          <p>Check real-time weather for any destination before you travel.</p>
        </div>

        <div className="planner-card">
          <h3>Search Destination Weather</h3>
          <input
            type="text"
            placeholder="e.g. Goa Beaches, Jaipur City, Manali"
            value={city}
            onChange={e => setCity(e.target.value)}
            onKeyDown={e => e.key === "Enter" && handleSearch()}
          />
          <button className="generate-btn" onClick={handleSearch} disabled={loading}>
            {loading ? "Fetching..." : "Get Weather"}
          </button>
        </div>

        {weather && (
          <div className="recommendations">
            <div className="info-card weather-card">
              <h4>🌡️ Temperature</h4>
              <p style={{ fontSize: "2rem", fontWeight: "bold" }}>{weather.temperatureCelsius}°C</p>
              <p>{weather.forecast}</p>
            </div>
            <div className="info-card hotel-card">
              <h4>📅 Best Time to Visit</h4>
              <p>{weather.bestTimeToVisit}</p>
              <p style={{ fontSize: "0.85rem", marginTop: "8px" }}>
                {weather.isInBestSeason ? "✅ Currently in best season!" : "⚠️ Not peak season right now"}
              </p>
            </div>
            <div className="info-card budget-card">
              <h4>💡 Travel Advice</h4>
              <p style={{ fontSize: "0.9rem" }}>{weather.travelAdvice}</p>
            </div>
            <div className="info-card activity-card">
              <h4>⭐ Suitability Score</h4>
              <p style={{ fontSize: "2rem", fontWeight: "bold" }}>{(weather.suitabilityScore * 10).toFixed(1)}/10</p>
              <p style={{ fontSize: "0.85rem" }}>{weather.recommendationSummary}</p>
            </div>
          </div>
        )}
      </div>
    </div>
  );
}

export default WeatherPage;
