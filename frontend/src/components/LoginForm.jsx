import { useState } from "react";
import { login, register, setAuthToken } from "../api";
import "bootstrap/dist/css/bootstrap.min.css";

export default function LoginForm({ onLogin }) {
  const [email, setEmail] = useState("");
  const [mode, setMode] = useState("login");
  const [message, setMessage] = useState("");

  const handleLogin = async () => {
    try {
      const res = await login(email);
      const token = res.data.token;
      localStorage.setItem("token", token);
      setAuthToken(token);
      onLogin();
    } catch (err) {
      setMessage("Eroare la autentificare. Verifică emailul.");
    }
  };

  const handleRegister = async () => {
    try {
      await register({
        email,
        name: "Nume implicit",
        phone: "0000000000",
        billingDetails: {
          name: "Nume Facturare",
          email,
          address: "Adresă completă",
          cui: "",
        },
      });
      setMessage("Cont creat. Acum te poți autentifica.");
      setMode("login");
    } catch (err) {
      setMessage("Eroare la înregistrare. Email existent?");
    }
  };

  return (
    <div className="container mt-5" style={{ maxWidth: 400 }}>
      <h3 className="mb-4 text-center">
        {mode === "login" ? "🔐 Autentificare" : "📝 Înregistrare"}
      </h3>

      {message && <div className="alert alert-info">{message}</div>}

      <div className="mb-3">
        <label className="form-label">Email</label>
        <input
          type="email"
          className="form-control"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          placeholder="ex: user@email.com"
        />
      </div>

      <button
        className="btn btn-primary w-100 mb-3"
        onClick={mode === "login" ? handleLogin : handleRegister}
      >
        {mode === "login" ? "Autentificare" : "Înregistrare"}
      </button>

      <div className="text-center">
        <small>
          {mode === "login" ? (
            <>
              Nu ai cont?{" "}
              <button
                className="btn btn-link p-0"
                onClick={() => setMode("register")}
              >
                Creează cont
              </button>
            </>
          ) : (
            <>
              Ai deja cont?{" "}
              <button
                className="btn btn-link p-0"
                onClick={() => setMode("login")}
              >
                Autentificare
              </button>
            </>
          )}
        </small>
      </div>
    </div>
  );
}
