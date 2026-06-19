import { useState, useContext } from "react";
import Navbar from "../components/Navbar";
import { AuthContext } from "../context/AuthContext";
import { getRecommendations, trackSelection } from "../services/recommendationService";
import "../styles/dashboard.css";

function RecommendationsPage() {
  const { user } = useContext(AuthContext);
  const [budget, setBudget] = useState("");
  const [recommendations, setRecommendations] = useState([]);
  const [loading, setLoading] = useState(false);
  const [selected, setSelected] = useState(null);

  const handleFetch = async () => {
    try {
      setLoading(true);
      setSelected(null);
      // userId from CSV data (1-based) — try matching or default to 1
      const userId = user?.csvUserId || 1;
      const data = await getRecommendations(userId, budget ? Number(budget) : null);
      setRecommendations(data.recommendations || []);
    } catch (e) {
      alert("Could not fetch recommendations. Make sure your backend is running.");
      console.error(e);
    } finally {
      setLoading(false);
    }
  };

  const handleSelect = async (rec) => {
    setSelected(rec);
    try {
      await trackSelection(user?.csvUserId || 1, rec.destinationName);
    } catch (e) { console.error(e); }
  };

  return (
    <div className="dashboard-layout">
      <Navbar />
      <div className="main-content">
        <div className="welcome-banner">
          <h2>🎯 AI Recommendations</h2>
          <p>Personalized destination recommendations based on travel data and your preferences.</p>
        </div>

        <div className="planner-card">
          <h3>Get Personalized Recommendations</h3>
          <label>Max Budget per Night (₹) — optional</label>
          <input
            type="number"
            placeholder="e.g. 3000"
            value={budget}
            onChange={e => setBudget(e.target.value)}
          />
          <button className="generate-btn" onClick={handleFetch} disabled={loading}>
            {loading ? "Loading..." : "Get Recommendations"}
          </button>
        </div>

        {recommendations.length > 0 && (
          <div>
            <h3 style={{ marginBottom: "20px" }}>🌍 Top Destinations for You</h3>
            <div className="recommendations">
              {recommendations.map((rec, i) => (
                <div
                  key={i}
                  className="info-card"
                  style={{ cursor: "pointer", border: selected?.destinationId === rec.destinationId ? "2px solid #2196f3" : "none" }}
                  onClick={() => handleSelect(rec)}
                >
                  <h4>#{i + 1} {rec.destinationName}</h4>
                  <p>📍 {rec.type}</p>
                  <p>⭐ Rating: {rec.averageRating}/5</p>
                  <p>🔥 Score: {rec.recommendationScore}/10</p>
                  <p>📅 Best time: {rec.bestTimeToVisit}</p>
                </div>
              ))}
            </div>
          </div>
        )}

        {selected && (
          <div className="planner-card" style={{ marginTop: "20px" }}>
            <h3>📍 {selected.destinationName}</h3>

            <div className="recommendations">
              <div className="info-card weather-card">
                <h4>🌤 Weather</h4>
                <p>{selected.weather?.forecast}</p>
                <p><strong>{selected.weather?.temperatureCelsius}°C</strong></p>
                <p style={{ fontSize: "0.8rem" }}>{selected.weather?.recommendationSummary}</p>
              </div>
            </div>

            {selected.recommendedHotels?.length > 0 && (
              <div style={{ marginTop: "20px" }}>
                <h4>🏨 Recommended Hotels</h4>
                <div className="recommendations">
                  {selected.recommendedHotels.map((h, i) => (
                    <div key={i} className="info-card hotel-card">
                      <h4>{h.name}</h4>
                      <p>{"★".repeat(h.starRating)} · ₹{h.pricePerNight}/night</p>
                      <p style={{ fontSize: "0.8rem" }}>{h.amenities}</p>
                    </div>
                  ))}
                </div>
              </div>
            )}

            {selected.recommendedActivities?.length > 0 && (
              <div style={{ marginTop: "20px" }}>
                <h4>🎯 Recommended Activities</h4>
                <div className="recommendations">
                  {selected.recommendedActivities.map((a, i) => (
                    <div key={i} className="info-card activity-card">
                      <h4>{a.name}</h4>
                      <p>{a.category} · {a.durationHours}h · {a.difficulty}</p>
                    </div>
                  ))}
                </div>
              </div>
            )}

            {selected.explanations?.length > 0 && (
              <div style={{ marginTop: "20px", background: "#f8fbff", borderRadius: "12px", padding: "20px" }}>
                <h4>💡 Why We Recommend This</h4>
                <ul style={{ paddingLeft: "20px", lineHeight: "2" }}>
                  {selected.explanations.map((e, i) => <li key={i}>{e}</li>)}
                </ul>
              </div>
            )}
          </div>
        )}
      </div>
    </div>
  );
}

export default RecommendationsPage;
