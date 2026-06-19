import { useState, useContext } from "react";
import { useNavigate } from "react-router-dom";
import { AuthContext } from "../context/AuthContext";
import { loginUser, registerUser } from "../services/authService";
import "../styles/auth.css";

function AuthTabs() {
  const [activeTab, setActiveTab] = useState("login");
  const [loading, setLoading] = useState(false);

  const navigate = useNavigate();
  const { login } = useContext(AuthContext);

  const [loginData, setLoginData] = useState({ email: "", password: "" });
  const [signupData, setSignupData] = useState({
    name: "",
    email: "",
    password: "",
    confirmPassword: "",
  });

  const handleLogin = async () => {
    if (!loginData.email.trim() || !loginData.password) {
      alert("Please enter both email and password.");
      return;
    }

    try {
      setLoading(true);

      const result = await loginUser({
        email: loginData.email,
        password: loginData.password,
      });

      localStorage.setItem("token", result.token);
      localStorage.setItem("user", JSON.stringify(result));

      login(result);
      navigate("/dashboard");
    } catch (error) {
      const msg =
        error?.response?.data?.message ||
        (typeof error?.response?.data === "string"
          ? error.response.data
          : null) ||
        error?.message ||
        "Invalid email or password";
      alert(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleSignup = async () => {
    if (!signupData.name.trim() || !signupData.email.trim() || !signupData.password) {
      alert("Please fill in all fields.");
      return;
    }

    if (signupData.password !== signupData.confirmPassword) {
      alert("Passwords do not match");
      return;
    }

    try {
      setLoading(true);

      await registerUser({
        name: signupData.name,
        email: signupData.email,
        password: signupData.password,
      });

      alert("Account created successfully! Please log in.");
      setActiveTab("login");
    } catch (error) {
      const msg =
        error?.response?.data?.message ||
        (typeof error?.response?.data === "string"
          ? error.response.data
          : null) ||
        error?.message ||
        "Unable to create account. Please try again.";
      alert(msg);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="auth-card">
      <div className="tabs">
        <button
          className={activeTab === "login" ? "active" : ""}
          onClick={() => setActiveTab("login")}
        >
          Login
        </button>
        <button
          className={activeTab === "signup" ? "active" : ""}
          onClick={() => setActiveTab("signup")}
        >
          Sign Up
        </button>
      </div>

      {activeTab === "login" ? (
        <div>
          <h3>Welcome Back 👋</h3>
          <p className="card-subtitle">
            Plan your next adventure with AI-powered travel recommendations.
          </p>

          <input
            type="email"
            placeholder="📧 Email"
            value={loginData.email}
            onChange={(e) =>
              setLoginData({ ...loginData, email: e.target.value })
            }
          />

          <input
            type="password"
            placeholder="🔒 Password"
            value={loginData.password}
            onChange={(e) =>
              setLoginData({ ...loginData, password: e.target.value })
            }
          />

          <button
            className="auth-btn"
            onClick={handleLogin}
            disabled={loading}
          >
            {loading ? "Logging In..." : "Login"}
          </button>
        </div>
      ) : (
        <div>
          <h3>Join TravelMate AI 🌍</h3>
          <p className="card-subtitle">
            Create your account and start planning amazing trips.
          </p>

          <input
            type="text"
            placeholder="👤 Full Name"
            value={signupData.name}
            onChange={(e) =>
              setSignupData({ ...signupData, name: e.target.value })
            }
          />

          <input
            type="email"
            placeholder="📧 Email"
            value={signupData.email}
            onChange={(e) =>
              setSignupData({ ...signupData, email: e.target.value })
            }
          />

          <input
            type="password"
            placeholder="🔒 Password"
            value={signupData.password}
            onChange={(e) =>
              setSignupData({ ...signupData, password: e.target.value })
            }
          />

          <input
            type="password"
            placeholder="🔒 Confirm Password"
            value={signupData.confirmPassword}
            onChange={(e) =>
              setSignupData({ ...signupData, confirmPassword: e.target.value })
            }
          />

          <button
            className="auth-btn"
            onClick={handleSignup}
            disabled={loading}
          >
            {loading ? "Creating..." : "Create Account"}
          </button>
        </div>
      )}
    </div>
  );
}

export default AuthTabs;