import { Link, useNavigate, useLocation } from "react-router-dom";
import { useContext } from "react";
import { AuthContext } from "../context/AuthContext";
import "../styles/dashboard.css";

function Navbar() {
  const navigate = useNavigate();
  const location = useLocation();
  const { logout, user } = useContext(AuthContext);

  const handleLogout = () => {
    logout();
    navigate("/");
  };

  const isActive = (path) =>
    location.pathname === path ? "menu-item active-menu" : "menu-item";

  return (
    <div className="sidebar">
      <div className="logo-section">
        <h2>🌍 TravelMate AI</h2>
        <p style={{ opacity: 0.7, fontSize: "0.85rem" }}>{user?.name || "Traveler"}</p>
      </div>

      <div className="menu-section">
        <Link to="/dashboard" className={isActive("/dashboard")}>🏠 Dashboard</Link>
        <Link to="/itineraries" className={isActive("/itineraries")}>🧳 My Trips</Link>
        <Link to="/weather" className={isActive("/weather")}>🌤 Weather</Link>
        <Link to="/settings" className={isActive("/settings")}>⚙ Settings</Link>
      </div>

      <div className="logout-section">
        <button className="logout-btn" onClick={handleLogout}>
          🚪 Logout
        </button>
      </div>
    </div>
  );
}

export default Navbar;
