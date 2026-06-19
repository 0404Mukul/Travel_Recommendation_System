import { useEffect, useState, useContext } from "react";
import { AuthContext } from "../context/AuthContext";
import Navbar from "../components/Navbar";
import { createItinerary, getSavedItineraries, deleteItinerary, getItineraryById } from "../services/itineraryService";
import { generateShareLink } from "../services/shareService";
import { getAiItinerary, getWeatherForDestination } from "../services/recommendationService";
import "../styles/dashboard.css";

const INTERESTS = ["Beach", "Adventure", "Cultural", "Nature", "City", "Historical", "Wellness", "Food"];

function Dashboard() {
  const { user } = useContext(AuthContext);

  // Planner form state
  const [destination, setDestination] = useState("");
  const [budget, setBudget] = useState("");
  const [days, setDays] = useState(5);
  const [partySize, setPartySize] = useState(2);
  const [isFamilyTrip, setIsFamilyTrip] = useState(false);
  const [selectedInterests, setSelectedInterests] = useState([]);

  // Results state
  const [aiResult, setAiResult] = useState(null);
  const [weather, setWeather] = useState(null);
  const [loading, setLoading] = useState(false);

  // Saved trips
  const [trips, setTrips] = useState([]);
  const [selectedTrip, setSelectedTrip] = useState(null);
  const [shareLink, setShareLink] = useState("");

  useEffect(() => { loadTrips(); }, []);

  const loadTrips = async () => {
    try {
      const data = await getSavedItineraries();
      setTrips(data);
    } catch (e) {
      console.error(e);
    }
  };

  const toggleInterest = (interest) => {
    setSelectedInterests(prev =>
      prev.includes(interest)
        ? prev.filter(i => i !== interest)
        : [...prev, interest]
    );
  };

  const handleGenerate = async () => {
    if (!destination.trim()) {
      alert("Please enter a destination.");
      return;
    }
    try {
      setLoading(true);
      setAiResult(null);
      setWeather(null);
      setShareLink("");

      // Fetch weather + AI itinerary in parallel
      const [weatherData, itineraryData] = await Promise.all([
        getWeatherForDestination(destination).catch(() => null),
        getAiItinerary({
          destinationName: destination,
          bestTimeToVisit: "Year-round",
          days: Number(days),
          isFamilyTrip,
          partySize: Number(partySize),
          maxBudgetPerNight: budget ? Number(budget) : null,
        }),
      ]);

      setWeather(weatherData);
      setAiResult(itineraryData);

      // Save to DB
      await createItinerary({
        destination,
        budget: budget || 0,
        interests: selectedInterests.join(", "),
        weatherInfo: weatherData
          ? `${weatherData.forecast}, ${weatherData.temperatureCelsius}°C`
          : "N/A",
        recommendations: itineraryData?.itinerary?.slice(0, 300) || "",
      });

      loadTrips();
    } catch (e) {
      console.error(e);
      alert("Could not generate itinerary. Please try again.");
    } finally {
      setLoading(false);
    }
  };

  const handleDelete = async (id) => {
    if (!window.confirm("Delete this itinerary?")) return;
    try {
      await deleteItinerary(id);
      loadTrips();
      if (selectedTrip?.id === id) setSelectedTrip(null);
    } catch (e) { console.error(e); }
  };

  const handleView = async (id) => {
    try {
      const trip = await getItineraryById(id);
      setSelectedTrip(trip);
      setAiResult(null);
      setShareLink("");
    } catch (e) { console.error(e); }
  };

  const handleShare = async (id) => {
    try {
      const res = await generateShareLink(id);
      const link = res.shareUrl || res.ShareUrl;
      setShareLink(link);
      await navigator.clipboard.writeText(link);
      alert("Share link copied to clipboard!");
    } catch (e) {
      console.error(e);
      alert("Could not generate share link.");
    }
  };

  return (
    <div className="dashboard-layout">
      <Navbar />
      <div className="main-content">

        {/* Welcome Banner */}
        <div className="welcome-banner">
          <h2>👋 Welcome back, {user?.name || "Traveler"}!</h2>
          <p>Plan your next adventure with AI-powered recommendations.</p>
        </div>

        {/* Planner Card */}
        <div className="planner-card">
          <h3>✈️ Plan Your Next Trip</h3>

          <label>Destination</label>
          <input
            type="text"
            placeholder="e.g. Goa Beaches, Jaipur City"
            value={destination}
            onChange={e => setDestination(e.target.value)}
          />

          <div style={{ display: "grid", gridTemplateColumns: "1fr 1fr 1fr", gap: "15px" }}>
            <div>
              <label>Budget per Night (₹)</label>
              <input
                type="number"
                placeholder="e.g. 2000"
                value={budget}
                onChange={e => setBudget(e.target.value)}
              />
            </div>
            <div>
              <label>Number of Days</label>
              <input
                type="number"
                min="1" max="30"
                value={days}
                onChange={e => setDays(e.target.value)}
              />
            </div>
            <div>
              <label>Party Size</label>
              <input
                type="number"
                min="1" max="20"
                value={partySize}
                onChange={e => setPartySize(e.target.value)}
              />
            </div>
          </div>

          <label style={{ display: "flex", alignItems: "center", gap: "10px", marginBottom: "20px" }}>
            <input
              type="checkbox"
              checked={isFamilyTrip}
              onChange={e => setIsFamilyTrip(e.target.checked)}
              style={{ width: "auto", marginBottom: 0 }}
            />
            Family Trip (with children)
          </label>

          <label>Interests</label>
          <div className="interest-grid">
            {INTERESTS.map(i => (
              <div
                key={i}
                className={`interest-card ${selectedInterests.includes(i) ? "active" : ""}`}
                onClick={() => toggleInterest(i)}
              >
                {i}
              </div>
            ))}
          </div>

          <button className="generate-btn" onClick={handleGenerate} disabled={loading}>
            {loading ? "⏳ Generating..." : "🚀 Generate Itinerary"}
          </button>
        </div>

        {/* Weather + AI Results */}
        {(weather || aiResult) && (
          <div className="planner-card">
            <h3>📋 Your Trip Plan — {destination}</h3>

            {weather && (
              <div className="recommendations" style={{ marginBottom: "20px" }}>
                <div className="info-card weather-card">
                  <h4>🌤 Weather</h4>
                  <p>{weather.forecast}</p>
                  <p><strong>{weather.temperatureCelsius}°C</strong></p>
                  <p style={{ fontSize: "0.85rem", marginTop: "8px" }}>{weather.recommendationSummary}</p>
                </div>
                <div className="info-card budget-card">
                  <h4>📅 Best Time</h4>
                  <p>{weather.bestTimeToVisit}</p>
                  <p style={{ fontSize: "0.85rem", marginTop: "8px" }}>{weather.travelAdvice}</p>
                </div>
              </div>
            )}

            {aiResult?.itinerary && (
              <div style={{ background: "#f8fbff", borderRadius: "12px", padding: "20px", whiteSpace: "pre-wrap", lineHeight: "1.7", fontSize: "0.95rem" }}>
                {aiResult.itinerary}
              </div>
            )}

            {aiResult && (
              <div className="recommendations" style={{ marginTop: "20px" }}>
                {aiResult.recommendedHotels?.slice(0, 3).map((h, i) => (
                  <div key={i} className="info-card hotel-card">
                    <h4>🏨 {h.name}</h4>
                    <p>{"★".repeat(h.starRating)} · ₹{h.pricePerNight}/night</p>
                    <p style={{ fontSize: "0.8rem" }}>{h.amenities}</p>
                  </div>
                ))}
                {aiResult.recommendedActivities?.slice(0, 3).map((a, i) => (
                  <div key={i} className="info-card activity-card">
                    <h4>🎯 {a.name}</h4>
                    <p>{a.category} · {a.durationHours}h · {a.difficulty}</p>
                  </div>
                ))}
              </div>
            )}
          </div>
        )}

        {/* Saved Trips */}
        <div className="saved-section">
          <h3>📌 Saved Itineraries</h3>
          {trips.length === 0 ? (
            <p style={{ color: "#888" }}>No saved itineraries yet. Generate one above!</p>
          ) : (
            <table className="trip-table">
              <thead>
                <tr>
                  <th>Destination</th>
                  <th>Budget/Night</th>
                  <th>Interests</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                {trips.map(trip => (
                  <tr key={trip.id}>
                    <td>{trip.destination}</td>
                    <td>₹{trip.budget}</td>
                    <td>{trip.interests || "—"}</td>
                    <td>
                      <button className="action-btn view-btn" onClick={() => handleView(trip.id)}>View</button>
                      <button className="action-btn share-btn" onClick={() => handleShare(trip.id)}>Share</button>
                      <button className="action-btn delete-btn" onClick={() => handleDelete(trip.id)}>Delete</button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </div>

        {/* Trip Detail View */}
        {selectedTrip && (
          <div className="planner-card" style={{ marginTop: "30px" }}>
            <h3>🧳 Trip Details — {selectedTrip.destination}</h3>
            <div className="recommendations">
              <div className="info-card weather-card">
                <h4>🌤 Weather</h4>
                <p>{selectedTrip.weatherInfo || "N/A"}</p>
              </div>
              <div className="info-card budget-card">
                <h4>💰 Budget</h4>
                <p>₹{selectedTrip.budget} / night</p>
              </div>
              <div className="info-card activity-card">
                <h4>🎯 Interests</h4>
                <p>{selectedTrip.interests || "Not specified"}</p>
              </div>
            </div>
            {selectedTrip.recommendations && (
              <div style={{ background: "#f8fbff", borderRadius: "12px", padding: "20px", marginTop: "15px", whiteSpace: "pre-wrap", lineHeight: "1.7" }}>
                {selectedTrip.recommendations}
              </div>
            )}
            {shareLink && (
              <div style={{ marginTop: "15px", padding: "12px", background: "#e8f5e9", borderRadius: "10px", wordBreak: "break-all" }}>
                🔗 Share link: <strong>{shareLink}</strong>
              </div>
            )}
            <button className="action-btn share-btn" style={{ marginTop: "15px" }} onClick={() => handleShare(selectedTrip.id)}>
              🔗 Generate Share Link
            </button>
          </div>
        )}

      </div>
    </div>
  );
}

export default Dashboard;
