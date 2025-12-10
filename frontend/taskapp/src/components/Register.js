// src/components/Register.js
import { useState, useEffect } from "react";
import { registerRequest } from "../Api";
import "./Auth.css";

export default function Register({ onSwitch }) {
  const [username, setUsername] = useState("");
  const [email, setEmail]     = useState("");
  const [password, setPassword] = useState("");
  const [msg, setMsg] = useState("");
  const [err, setErr] = useState("");
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    console.log(">>> Register.js montado");
  }, []);

  async function handleSubmit(e) {
    e.preventDefault();
    if (loading) {
      console.log(">>> Ya se está registrando, ignorando submit doble");
      return;
    }

    console.log(">>> Intentando registro...");
    setMsg("");
    setErr("");
    setLoading(true);

    try {
      const data = await registerRequest(username, email, password);
      console.log(">>> Registro exitoso (raw):", data);

      setMsg("Registro exitoso. Ahora inicia sesión.");
      setUsername(""); setEmail(""); setPassword("");

      setTimeout(() => {
        try { onSwitch(); } catch (ignore) {}
      }, 800);

    } catch (error) {
      console.error(">>> Error en registro:", error);
      const message = error?.message ?? String(error);
      setErr(message);
    } finally {
      setLoading(false);
    }
  }

  function handleButtonClick(e) {
    console.log(">>> Botón registrarse clickeado");
    handleSubmit(e); // Llama al submit manualmente
  }

  return (
    <div className="auth-container fade-in">
      <h2>Crear cuenta</h2>

      {/* El onSubmit sigue por si alguien presiona Enter */}
      <form className="auth-form" onSubmit={handleSubmit}>

        <input
          value={username}
          onChange={e => setUsername(e.target.value)}
          placeholder="Nombre de usuario"
          required
        />

        <input
          value={email}
          onChange={e => setEmail(e.target.value)}
          type="email"
          placeholder="Correo"
          required
        />

        <input
          value={password}
          onChange={e => setPassword(e.target.value)}
          type="password"
          placeholder="Contraseña"
          required
        />

        {err && <p className="auth-error">{err}</p>}
        {msg && <p className="auth-info">{msg}</p>}

        <button
          type="button"   // ← IMPORTANTE
          className="auth-btn"
          onClick={handleButtonClick}
          disabled={loading}
        >
          {loading ? "Registrando..." : "Registrarse"}
        </button>
      </form>

      <p className="auth-switch">
        ¿Ya tienes cuenta?{" "}
        <button className="link" onClick={onSwitch}>
          Iniciar sesión
        </button>
      </p>
    </div>
  );
}
