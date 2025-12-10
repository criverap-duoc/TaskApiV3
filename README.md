TaskApi V3 — Fullstack Task Manager (React + .NET 8, JWT Auth)

TaskApi V3 es la evolución natural de los proyectos TaskApi V1 y V2, integrando ahora un frontend completo en React y un backend robusto en .NET 8 con autenticación JWT (access y refresh tokens), protección de rutas, CRUD de tareas y manejo avanzado de usuarios.

Este proyecto está pensado para portafolio profesional y como base de aplicaciones modernas con arquitectura limpia, escalable y segura.

🚀 Tecnologías principales
Backend (TaskApi V3 – .NET 8 / C#)

.NET 8 Web API

Entity Framework Core

SQLite (para persistencia liviana)

JSON Web Tokens (JWT)

Refresh Tokens persistentes

Patrón DTO

Middleware de autenticación

CORS habilitado

CRUD completo de tareas

Frontend (React)

React 18

react-router-dom (Rutas y protección de páginas)

Hooks (useState, useEffect, useNavigate)

Fetch API para consumo del backend

Modo oscuro

LocalStorage para manejo de tokens

Animaciones CSS y componentes reutilizables

📌 Principales mejoras respecto a V1 y V2
✔ Comparado con TaskApi V1

Antes: solo API básica, sin usuarios.

Ahora:

Autenticación JWT

Usuarios persistentes

Sistema de login/registro

Validaciones

Tokens seguros

✔ Comparado con TaskApi V2

Antes: API mejorada pero sin frontend, sin refresh tokens.

Ahora:

Refresh Tokens con persistencia en DB

React frontend completo

Rutas protegidas

Formularios con estados y validación

UI moderna con tema oscuro

Manejo de errores del backend

Listado, edición, creación y eliminación visual de tareas

✔ Nuevas implementaciones exclusivas de TaskApi V3

Arquitectura fullstack completa

Separación clara de capas backend + frontend

Aislamiento por DTOs

Tokens almacenados de forma segura

Actualización automática de interfaz sin recargar

CSS modularizado por componente

Experiencia de usuario más profesional

🗂 Estructura del proyecto
Backend
backend/
└── TaskApiV3/
    ├── controllers/
    │   ├── AuthController.cs
    │   └── TasksController.cs
    ├── data/
    │   └── AppDbContext.cs
    ├── DTOs/
    │   └── TaskDto.cs
    ├── models/
    │   ├── RefreshToken.cs
    │   ├── Task.cs
    │   └── User.cs
    ├── Properties/
    │   └── launchSettings.json
    ├── services/
    ├── app.db
    ├── tasks.db
    ├── tasks.json
    ├── appsettings.json
    ├── appsettings.Development.json
    ├── Program.cs
    ├── TaskApiV3.csproj
    ├── TaskApiV3.http
    └── TaskApiV3.sln

Frontend (React)
frontend/
└── taskapp/
    ├── src/
    │   ├── components/
    │   │   ├── Auth.css
    │   │   ├── Header.css
    │   │   ├── Header.js
    │   │   ├── Login.js
    │   │   ├── Register.js
    │   │   ├── TaskForm.css
    │   │   ├── TaskForm.js
    │   │   ├── TaskItem.css
    │   │   ├── TaskItem.js
    │   │   ├── TaskList.css
    │   │   ├── TaskList.js
    │   │   ├── Tasks.css
    │   ├── Api.js
    │   ├── App.css
    │   ├── App.js
    │   ├── Dark.css
    │   ├── index.css
    │   ├── index.js
    │   └── reportWebVitals.js
    ├── package.json

🔐 Autenticación (JWT + Refresh Tokens)

El backend implementa:

Access Token de corta duración

Refresh Token persistente en la base de datos

Regeneración automática

Endpoint seguro de renovación

Logout que invalida el refresh token

Middleware que protege rutas como /api/tasks

En el frontend:

Tokens almacenados en localStorage

Redirecciones con useNavigate

Rutas protegidas en React Router

Manejo de expiración y errores

📝 Funciones principales del sistema
Usuario

Registro

Login

Refresh Token

Logout

Protección de rutas desde frontend

Tareas

Crear tarea

Editar tarea

Eliminar

Listar

Renderizado dinámico

Animaciones al agregar o eliminar

Validación de datos

▶️ Cómo ejecutar el proyecto
Backend
cd backend/TaskApiV3
dotnet restore
dotnet ef database update   # si corresponde
dotnet run

Frontend
cd frontend/taskapp
npm install
npm start

📦 Build de producción (frontend)
npm run build

📚 Objetivo del proyecto

TaskApi V3 está diseñado como un proyecto fullstack completo para portafolio profesional, demostrando:

Conocimientos de C#, .NET 8

Desarrollo de Web APIs modernas

Autenticación y seguridad

Desarrollo frontend en React

Integración fullstack

Buenas prácticas y arquitectura limpia