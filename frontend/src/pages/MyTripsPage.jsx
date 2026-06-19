import { useEffect, useState } from "react";
import Navbar from "../components/Navbar";
import { getSavedItineraries, deleteItinerary, getItineraryById } from "../services/itineraryService";
import { generateShareLink } from "../services/shareService";
import "../styles/dashboard.css";

function MyTripsPage() {
  const [trips, setTrips] = useState([]);
  const [selectedTrip, setSelectedTrip] = useState(null);
  const [shareLink, setShareLink] = useState("");

  useEffect(() => { loadTrips(); }, []);

  const loadTrips = async () => {
    try {
      const data = await getSavedItineraries();
      setTrips(data);
    } catch (e) { console.error(e); }
  };

  const handleView = async (id) => {
    try {
      const trip = await getItineraryById(id);
      setSelectedTrip(trip);
      setShareLink("");
    } catch (e) { console.error(e); }
  };

  const handleDelete = async (id) => {
    if (!window.confirm("Delete this itinerary?")) return;
    try {
      await deleteItinerary(id);
      loadTrips();
      if (selectedTrip?.id === id) setSelectedTrip(null);
    } catch (e) { console.error(e); }
  };

  const handleShare = async (id) => {
    try {
      const res = await generateShareLink(id);
      const link = `${window.location.origin}/share/${res.token || res}`;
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
        <div className="welcome-banner">
          <h2>🧳 My Trips</h2>
          <p>View and manage all your saved itineraries.</p>
        </div>

        <div className="saved-section">
          {trips.length === 0 ? (
            <div className="planner-card">
              <p style={{ color: "#888", textAlign: "center" }}>No saved trips yet. Go to Dashboard to plan one!</p>
            </div>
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

        {selectedTrip && (
          <div className="planner-card" style={{ marginTop: "30px" }}>
            <h3>🧳 {selectedTrip.destination}</h3>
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
                🔗 <strong>{shareLink}</strong>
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

export default MyTripsPage;
