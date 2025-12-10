// src/components/Header.js
import "./Header.css";


export default function Header({ darkMode, onToggleDark, isLogged, onLogout, onNavigate }) {
  return (
    <header className="header">
      <div className="left">
        <h2 className="logo" onClick={() => onNavigate(isLogged ? "tasks" : "login")}>
          TaskApp
        </h2>
      </div>

      <div className="right">
        <button onClick={onToggleDark} className="btn-dark">
          {darkMode ? "☀️" : "🌙"}
        </button>

        {!isLogged && (
          <>
            <button className="btn" onClick={() => onNavigate("login")}>Login</button>
            <button className="btn" onClick={() => onNavigate("register")}>Registro</button>
          </>
        )}

        {isLogged && (
          <button className="btn-logout" onClick={onLogout}>
            Cerrar sesión
          </button>
        )}
      </div>
    </header>
  );
}
