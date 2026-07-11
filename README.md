<p align="center">
  <img src="admin-dashboard/public/assets/gro-logo.svg" alt="GRO Logo" width="220" />
</p>

<h1 align="center">GRO — Smart Adaptive Learning Platform</h1>

<p align="center">
  <strong>A full-featured, AI-powered e-learning platform with adaptive roadmaps, content recommendation, auto-generated exams, and a complete admin panel.</strong>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white" alt=".NET 10" />
  <img src="https://img.shields.io/badge/Angular-v21-DD0031?logo=angular&logoColor=white" alt="Angular 21" />
  <img src="https://img.shields.io/badge/Tailwind_CSS-v4-06B6D4?logo=tailwindcss&logoColor=white" alt="Tailwind CSS 4" />
  <img src="https://img.shields.io/badge/SQL_Server-Database-CC2927?logo=microsoftsqlserver&logoColor=white" alt="SQL Server" />
  <img src="https://img.shields.io/badge/Qdrant-Vector_DB-FF3B30?logo=qdrant&logoColor=white" alt="Qdrant" />
</p>

---

## 🗂️ Monorepo Structure

This repository is organized as a monorepo containing three core components of the GRO ecosystem:

### 1. [Backend Services](./backend)
* **Technology:** ASP.NET Core 10 Web API, EF Core, SQL Server, Qdrant Vector DB.
* **Features:** Personalization engine, AI roadmaps (Gemini/Bedrock), automatic transcription (Whisper.net), Stripe checkout integration, semantic search, and course management APIs.
* 👉 [Read the Backend README](./backend/README.md) for setup and API details.

### 2. [Main Student & Instructor App](./main-frontend)
* **Technology:** Angular 21, TypeScript, Tailwind CSS.
* **Features:** Responsive interface for students to learn, take adaptive exams, track progress, chat with AI, and for instructors to build courses and view earnings.
* 👉 [Read the Main Frontend README](./main-frontend/README.md) for configuration and setup.

### 3. [Admin Dashboard](./admin-dashboard)
* **Technology:** Angular 21, Tailwind CSS, TypeScript, Vitest.
* **Features:** Dedicated platform control room to manage users, approve courses, screening instructor applications, edit AI-curated sources, and track platform-wide activity logs.
* 👉 [Read the Admin Dashboard README](./admin-dashboard/README.md) for details.

---

## 🚀 Getting Started

To get the full platform running locally:

1. **Database & Services:** Spin up the SQL Server database and Qdrant vector database (see [Backend Configuration](./backend/README.md#-configuration)).
2. **Backend API:** Start the ASP.NET Core application from the `backend/` directory.
3. **Apps:** Run both frontends simultaneously:
   - Run `npm install` and `npm start` in `main-frontend/` (port `4200`).
   - Run `npm install` and `npm start` in `admin-dashboard/` (port `4201` or another designated port).

---

<p align="center">
  Built with ❤️ by the GRO Team
</p>
