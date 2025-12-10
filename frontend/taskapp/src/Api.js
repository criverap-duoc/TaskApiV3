// src/Api.js
const API_URL = "http://localhost:5087/api";

// ------------------------------
// Helpers
// ------------------------------
function getAccessToken() {
  return localStorage.getItem("accessToken");
}
function getRefreshToken() {
  return localStorage.getItem("refreshToken");
}

function getAuthHeaders() {
  const token = getAccessToken();
  return token ? { Authorization: `Bearer ${token}` } : {};
}

// ------------------------------
// AUTH
// ------------------------------
export async function loginRequest(email, password) {
  const res = await fetch(`${API_URL}/auth/login`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ email, password }),
  });

  if (!res.ok) {
    const text = await res.text();
    throw new Error(text || "Login fallido");
  }

  return res.json(); // { accessToken, refreshToken, user }
}

export async function registerRequest(username, email, password) {
  try {
    const response = await fetch(`${API_URL}/auth/register`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ username, email, password })
    });

    console.log(">>> Status registro:", response.status);

    const raw = await response.text();
    console.log(">>> RAW registro:", raw);

    if (!response.ok) {
      throw new Error(raw || "Error en registro");
    }

    // Si no viene JSON, igual devolvemos algo válido
    if (!raw.trim()) return { ok: true };

    let data;
    try {
      data = JSON.parse(raw);
    } catch {
      data = { message: raw };
    }

    return data;

  } catch (err) {
    console.error(">>> Error en registerRequest:", err);
    throw err;
  }
}



export async function refreshRequest(refreshToken) {
  const res = await fetch(`${API_URL}/auth/refresh`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(refreshToken),
  });

  if (!res.ok) {
    throw new Error("Refresh failed");
  }

  return res.json(); // { accessToken, refreshToken }
}

// ------------------------------
// TASKS
// ------------------------------
export async function getTasks(admin = false) {
  const url = admin ? `${API_URL}/task/all` : `${API_URL}/task`;

  const res = await fetch(url, {
    headers: { ...getAuthHeaders() },
  });

  if (!res.ok) {
    const text = await res.text();
    throw new Error(text || "Error al obtener tareas");
  }

  return res.json();
}

export async function createTask(task) {
  const res = await fetch(`${API_URL}/task`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      ...getAuthHeaders(),
    },
    body: JSON.stringify(task),
  });

  if (!res.ok) {
    const text = await res.text();
    throw new Error(text || "Error al crear tarea");
  }

  return res.json();
}

export async function updateTask(id, task) {
  const res = await fetch(`${API_URL}/task/${id}`, {
    method: "PUT",
    headers: {
      "Content-Type": "application/json",
      ...getAuthHeaders(),
    },
    body: JSON.stringify(task),
  });

  if (!res.ok) {
    const text = await res.text();
    throw new Error(text || "Error al actualizar tarea");
  }

  return res.json();
}

export async function deleteTask(id) {
  const res = await fetch(`${API_URL}/task/${id}`, {
    method: "DELETE",
    headers: getAuthHeaders(),
  });

  if (!res.ok) {
    const text = await res.text();
    throw new Error(text || "Error al eliminar tarea");
  }

  return true;
}

export async function archiveTask(id) {
  const res = await fetch(`${API_URL}/task/${id}/archive`, {
    method: "PATCH",
    headers: getAuthHeaders(),
  });

  if (!res.ok) {
    const text = await res.text();
    throw new Error(text || "Error al archivar tarea");
  }

  return res.json();
}
