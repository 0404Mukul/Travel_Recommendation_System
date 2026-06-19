import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { getSharedItinerary } from "../services/shareService";
import "../styles/dashboard.css";

function SharedTripPage() {
  const { token } = useParams();
  const [trip, setTrip] = useState(null);
  const [error, setError] = useState("");

  useEffect(() => {
    const load = async () => {
      try {
        const data = await getSharedItinerary(token);
        setTrip(data);
      } catch {
        setError("This shared link is invalid or has expired.");
      }
    };
    load();
  }, [token]);

  if (error) return (
    <div style={{ display: "flex", justifyContent: "center", alignItems: "center", minHeight: "100vh" }}>
      <div className="planner-card" style={{ maxWidth: "500px", textAlign: "center" }}>
        <h3>❌ {error}</h3>
        <a href="/" style={{ color: "#2196f3" }}>Go to TravelMate</a>
      </div>
    </div>
  );

  if (!trip) return (
    <div style={{ display: "flex", justifyContent: "center", alignItems: "center", minHeight: "100vh" }}>
      <p>Loading trip...</p>
    </div>
  );

  return (
    <div style={{ maxWidth: "800px", margin: "40px auto", padding: "20px" }}>
      <div className="welcome-banner">
        <h2>🌍 {trip.destination}</h2>
        <p>Shared itinerary from TravelMate AI</p>
      </div>

      <div className="recommendations">
        <div className="info-card weather-card">
          <h4>🌤 Weather</h4>
          <p>{trip.weatherInfo || "N/A"}</p>
        </div>
        <div className="info-card budget-card">
          <h4>💰 Budget</h4>
          <p>₹{trip.budget} / night</p>
        </div>
        <div className="info-card activity-card">
          <h4>🎯 Interests</h4>
          <p>{trip.interests || "Not specified"}</p>
        </div>
      </div>

      {trip.recommendations && (
        <div className="planner-card">
          <h3>📋 Itinerary</h3>
          <div style={{ whiteSpace: "pre-wrap", lineHeight: "1.7" }}>
            {trip.recommendations}
          </div>
        </div>
      )}

      <div style={{ textAlign: "center", marginTop: "20px" }}>
        <a href="/" className="generate-btn" style={{ display: "inline-block", textDecoration: "none", padding: "12px 30px" }}>
          Plan Your Own Trip →
        </a>
      </div>
    </div>
  );
}

export default SharedTripPage;
