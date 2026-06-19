import { useState, useContext } from "react";
import Navbar from "../components/Navbar";
import { AuthContext } from "../context/AuthContext";
import "../styles/dashboard.css";

function SettingsPage() {
  const { user, logout } = useContext(AuthContext);
  const [confirmed, setConfirmed] = useState(false);

  return (
    <div className="dashboard-layout">
      <Navbar />
      <div className="main-content">
        <div className="welcome-banner">
          <h2>⚙ Settings</h2>
          <p>Manage your account preferences.</p>
        </div>

        <div className="planner-card">
          <h3>👤 Account Info</h3>
          <p><strong>Name:</strong> {user?.name}</p>
          <p><strong>Email:</strong> {user?.email}</p>
        </div>

        <div className="planner-card">
          <h3>🚪 Sign Out</h3>
          <p style={{ color: "#666", marginBottom: "15px" }}>
            You will be logged out of your account.
          </p>
          {!confirmed ? (
            <button className="action-btn delete-btn" style={{ padding: "12px 24px" }} onClick={() => setConfirmed(true)}>
              Log Out
            </button>
          ) : (
            <div>
              <p style={{ color: "#dc3545", marginBottom: "12px" }}>Are you sure?</p>
              <button className="action-btn delete-btn" style={{ padding: "12px 24px", marginRight: "10px" }} onClick={logout}>
                Yes, Log Out
              </button>
              <button className="action-btn view-btn" style={{ padding: "12px 24px" }} onClick={() => setConfirmed(false)}>
                Cancel
              </button>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}

export default SettingsPage;
