// src/components/Login.js
import { useState } from "react";
import "./Auth.css";

export default function Login({ onSwitch, onLoginSuccess }) {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState(null);
  const [loading, setLoading] = useState(false);

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);
    setError(null);

    console.log(">>> Intentando login...");

    try {
      const response = await fetch("http://localhost:5087/api/Auth/login", {
        method: "POST",
        headers: {
          "Content-Type": "application/json"
        },
        body: JSON.stringify({ email, password })
      });

      console.log(">>> Status login:", response.status);

      const raw = await response.text();
      console.log(">>> Respuesta RAW:", raw);

      if (!response.ok) {
        throw new Error(raw || "Error en login");
      }

      const data = JSON.parse(raw);
      console.log(">>> Login exitoso:", data);

      // ⬅️ IMPORTANTE: ahora avisamos al padre
      if (onLoginSuccess) {
        onLoginSuccess(data);
      }

    } catch (err) {
      console.error(">>> Catch error:", err);
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="auth-container fade-in">
      <form onSubmit={handleSubmit} className="auth-form">
        <h2>Login</h2>

        <input
          type="text"
          placeholder="Email"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          required
        />

        <input
          type="password"
          placeholder="Password"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
          required
        />

        <button type="submit" className="auth-lg" disabled={loading}>
          {loading ? "Cargando..." : "Iniciar sesión"}
        </button>

        {error && <p className="error-message">{error}</p>}

        <p className="auth-switch">
          ¿No tienes cuenta?{" "}
          <button className="link" type="button" onClick={onSwitch}>
            Registrarse
          </button>
        </p>
      </form>
    </div>
  );
}
