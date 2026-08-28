import { useState } from "react";
import { useNavigate, Link } from "react-router-dom";
import { useAuth } from "../context/AuthContext";

const roleHome = {
  Doctor: "/doctor",
  Patient: "/patient",
  Nurse: "/nurse",
  Pharmacy: "/pharmacy",
};

const DEFAULT_EMAIL = "doctor@test.com";
const DEFAULT_PASSWORD = "Test@123";

export default function Login() {
  const { login } = useAuth();
  const navigate = useNavigate();
  const [email, setEmail] = useState(DEFAULT_EMAIL);
  const [password, setPassword] = useState(DEFAULT_PASSWORD);
  const [error, setError] = useState("");
  const [debugInfo, setDebugInfo] = useState(null);
  const [loading, setLoading] = useState(false);

  // Real login - calls the backend API and checks the database.
  const handleLoginClick = async () => {
    setError("");
    setDebugInfo(null);
    setLoading(true);
    try {
      const data = await login(email, password);
      navigate(roleHome[data.role] || "/login");
    } catch (err) {
      if (err.response) {
        setError(err.response.data?.message || "Login failed.");
        setDebugInfo(`Status ${err.response.status}: ${JSON.stringify(err.response.data)}`);
      } else if (err.request) {
        setError("Could not reach the server.");
        setDebugInfo(`Backend not reachable at ${err.config?.baseURL}${err.config?.url}`);
      } else {
        setError("Unexpected error.");
        setDebugInfo(err.message);
      }
    } finally {
      setLoading(false);
    }
  };

  // Dev bypass - skips the API entirely so you can view/navigate the portals
  // without a working backend or seeded database. Data inside each portal
  // will still be empty/fail to load since there's no real token, but you
  // can see every screen and click through the UI.
  const continueAs = (role) => {
    const fakeAuthData = { token: "dev-bypass-token", userId: 1, fullName: `Demo ${role}`, role };
    localStorage.setItem("token", fakeAuthData.token);
    localStorage.setItem("user", JSON.stringify(fakeAuthData));
    window.location.href = roleHome[role]; // full reload so AuthContext picks up the fake user
  };

  return (
    <div className="auth-page">
      <div className="auth-form">
        <h2>Healthcare Management System</h2>

        <input type="email" placeholder="Email" value={email} onChange={(e) => setEmail(e.target.value)} />
        <input type="password" placeholder="Password" value={password} onChange={(e) => setPassword(e.target.value)} />
        {error && <p className="error">{error}</p>}
        {debugInfo && (
          <p style={{ fontSize: "0.75rem", color: "#b45309", background: "#fffbeb", padding: "0.5rem", borderRadius: "4px", wordBreak: "break-word" }}>
            {debugInfo}
          </p>
        )}
        <button type="button" onClick={handleLoginClick} disabled={loading}>
          {loading ? "Logging in..." : "Log In (real API)"}
        </button>

        <p>No account? <Link to="/register">Register</Link></p>

        <hr style={{ width: "100%", border: "none", borderTop: "1px solid #eee", margin: "0.5rem 0" }} />

        <p style={{ fontSize: "0.8rem", color: "#666", marginBottom: "0.25rem" }}>
          Skip login and jump straight into a portal (no backend needed):
        </p>
        <div style={{ display: "flex", gap: "0.4rem", flexWrap: "wrap" }}>
          <button type="button" onClick={() => continueAs("Doctor")}>Doctor</button>
          <button type="button" onClick={() => continueAs("Patient")}>Patient</button>
          <button type="button" onClick={() => continueAs("Nurse")}>Nurse</button>
          <button type="button" onClick={() => continueAs("Pharmacy")}>Pharmacy</button>
        </div>
      </div>
    </div>
  );
}
