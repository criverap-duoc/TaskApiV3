// src/App.js
import React, { useEffect, useState } from "react";



import Header from "./components/Header";
import Login from "./components/Login";
import Register from "./components/Register";
import TaskForm from "./components/TaskForm";
import TaskList from "./components/TaskList";

import {
  getTasks,
  createTask,
  updateTask,
  deleteTask,
  archiveTask,
} from "./Api";

// estilos
import "./App.css";
import "./Dark.css";
import "./components/Auth.css";
import "./components/Tasks.css";
import "./components/Header.css";

export default function App() {
  const [view, setView] = useState("login");
  const [accessToken, setAccessToken] = useState(
    localStorage.getItem("accessToken") || ""
  );
  const [tasks, setTasks] = useState([]);
  const [darkMode, setDarkMode] = useState(false);

  // -------------------------------
  // MODO OSCURO
  // -------------------------------
  useEffect(() => {
    const saved = localStorage.getItem("darkMode");
    if (saved === "true") {
      setDarkMode(true);
      document.body.classList.add("dark");
    }
  }, []);

  function toggleDarkMode() {
    const nm = !darkMode;
    setDarkMode(nm);
    if (nm) document.body.classList.add("dark");
    else document.body.classList.remove("dark");
    localStorage.setItem("darkMode", nm);
  }

  // -------------------------------
  // CAMBIO DE TOKEN → CARGA TAREAS
  // -------------------------------
  useEffect(() => {
    if (accessToken) {
      setView("tasks");
      loadTasks();
    } else {
      setView("login");
      setTasks([]);
    }
  }, [accessToken]);

  // -------------------------------
  // CARGAR TAREAS
  // -------------------------------
  async function loadTasks() {
    try {
      const data = await getTasks();
      setTasks(Array.isArray(data) ? data : []);
    } catch (err) {
      console.error("Error cargando tareas:", err?.message ?? err);
      if (String(err).toLowerCase().includes("unauthoriz")) {
        logout();
      }
    }
  }

  // -------------------------------
  // CRUD
  // -------------------------------
  async function handleCreate(task) {
    try {
      await createTask(task);
      await loadTasks();
    } catch (err) {
      console.error("create error:", err?.message ?? err);
    }
  }

  async function handleUpdate(id, updated) {
    try {
      await updateTask(id, updated);
      await loadTasks();
    } catch (err) {
      console.error("update error:", err?.message ?? err);
    }
  }

  async function handleDelete(id) {
    try {
      await deleteTask(id);
      await loadTasks();
    } catch (err) {
      console.error("delete error:", err?.message ?? err);
    }
  }

  async function handleArchive(id) {
    try {
      await archiveTask(id);
      await loadTasks();
    } catch (err) {
      console.error("archive error:", err?.message ?? err);
    }
  }

  // -------------------------------
  // LOGOUT
  // -------------------------------
  function logout() {
    localStorage.removeItem("accessToken");
    localStorage.removeItem("refreshToken");
    setAccessToken("");
    setView("login");
  }

  // -------------------------------
  // LOGIN SUCCESS (CORREGIDO)
  // -------------------------------
  function onLoginSuccess(data) {
    if (!data) return;

    // Tomar el token correcto: backend puede enviar accessToken o token
    const token = data.accessToken || data.token;
    if (token) {
      localStorage.setItem("accessToken", token);
      setAccessToken(token); // dispara el useEffect → view = "tasks"
    }

    // Guardar refreshToken si existe
    if (data.refreshToken) {
      localStorage.setItem("refreshToken", data.refreshToken);
    }

    console.log(">>> LOGIN SUCCESS, token guardado:", token);
  }

  // -------------------------------
  // NAVEGACIÓN
  // -------------------------------
  function navigateTo(v) {
    setView(v);
  }

  // -------------------------------
  // RENDER
  // -------------------------------
  return (
    <>
      <Header
        darkMode={darkMode}
        onToggleDark={toggleDarkMode}
        isLogged={!!accessToken}
        onLogout={logout}
        onNavigate={navigateTo}
      />

      <div className="app-container" style={{ minHeight: "60vh" }}>
        {view === "login" && (
          <Login
            onSwitch={() => setView("register")}
            onLoginSuccess={onLoginSuccess}
          />
        )}

        {view === "register" && (
          <Register
            onSwitch={() => setView("login")}
          />
        )}

        {view === "tasks" && (
          <>
            <div
              style={{
                display: "flex",
                justifyContent: "space-between",
                alignItems: "center",
                marginBottom: 12,
              }}
            >
              <h1 className="app-title">Administrador de Tareas</h1>
              <button className="logout-btn" onClick={logout}>
                Cerrar sesión
              </button>
            </div>

            <TaskForm onCreate={handleCreate} />
            <TaskList
              tasks={tasks}
              onDelete={handleDelete}
              onUpdate={handleUpdate}
              onArchive={handleArchive}
            />
          </>
        )}
      </div>
    </>
  );
}
