<p align="center">
  <img src="public/assets/gro-logo.svg" alt="GRO Logo" width="200" />
</p>

<h1 align="center">GRO Admin Dashboard</h1>

<p align="center">
  <strong>Admin panel for the Smart Adaptive Learning Platform — manage users, instructors, courses & AI-curated learning sources.</strong>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Angular-v21-DD0031?logo=angular&logoColor=white" alt="Angular 21" />
  <img src="https://img.shields.io/badge/TypeScript-5.9-3178C6?logo=typescript&logoColor=white" alt="TypeScript" />
  <img src="https://img.shields.io/badge/Tailwind_CSS-v4-06B6D4?logo=tailwindcss&logoColor=white" alt="Tailwind CSS 4" />
  <img src="https://img.shields.io/badge/Vitest-v4-6E9F18?logo=vitest&logoColor=white" alt="Vitest" />
  <img src="https://img.shields.io/badge/License-Private-grey" alt="Private" />
</p>

---

## 📋 Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Tech Stack](#tech-stack)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
  - [Prerequisites](#prerequisites)
  - [Installation](#installation)
  - [Environment Configuration](#environment-configuration)
  - [Running the App](#running-the-app)
- [Architecture](#architecture)
  - [Authentication Flow](#authentication-flow)
  - [Routing & Lazy Loading](#routing--lazy-loading)
  - [State Management](#state-management)
- [Available Scripts](#available-scripts)
- [API Integration](#api-integration)
- [Contributing](#contributing)

---

## Overview

**GRO Admin Dashboard** is a standalone Angular application that serves as the administrative control center for the **Smart Adaptive Learning Platform**. It connects to a .NET backend API and provides administrators with full visibility and management capabilities over the platform's ecosystem — including students, instructors, courses, and AI-powered learning resources.

---

## Features

### 🏠 Dashboard Home
- Platform-wide statistics at a glance (total users, students, instructors, active users, published/pending courses, AI source topics)
- Real-time activity feed with tabbed filtering (Instructor / Student / AI)
- Quick-action navigation cards

### 👥 User Management
- Paginated, searchable user list with role and status filters
- Detailed user profiles including certificates, learning roadmaps, course progress, and feedback
- Bulk email functionality for selected users

### 🎓 Instructor Applications
- Review incoming instructor applications with AI qualification scores
- Identity verification status tracking (verified / pending / failed)
- Video demo and document (CV, Government ID, Selfie) review
- Approve or reject applications with one click

### 📚 Course Management
- List courses filtered by review status
- Detailed course review with modules, lectures, pricing, and instructor info
- Status workflow: **In Review → Request Changes → Approve / Reject**

### 🤖 AI Sources
- Browse and manage AI-curated learning source topics
- Filter by source type (Official, Trusted, Educational)
- Sort by request count or roadmap usage
- Inline editing of source URLs and types via modal

### 🔐 Authentication
- JWT-based login with access & refresh tokens
- Automatic token refresh with request queuing on 401 responses
- Route guards protecting all dashboard routes
- Profile picture and user name display from auth data

---

## Tech Stack

| Layer           | Technology                                                             |
| --------------- | ---------------------------------------------------------------------- |
| **Framework**   | [Angular 21](https://angular.dev/) (Standalone Components)             |
| **Language**    | [TypeScript 5.9](https://www.typescriptlang.org/)                      |
| **Styling**     | [Tailwind CSS 4](https://tailwindcss.com/) via PostCSS                 |
| **HTTP**        | Angular `HttpClient` with functional interceptors                      |
| **Routing**     | Angular Router with lazy-loaded components & auth guards               |
| **State**       | Angular Signals (`signal`, `computed`)                                  |
| **Testing**     | [Vitest 4](https://vitest.dev/)                                        |
| **Formatting**  | [Prettier](https://prettier.io/)                                       |
| **Backend API** | .NET REST API (`smartadaptivelearningplatform.runasp.net`)              |

---

## Project Structure

```
Dashboard/
├── public/
│   ├── assets/              # SVG icons and image assets
│   └── favicon.ico
├── src/
│   ├── environments/
│   │   └── environment.ts   # API URL configuration
│   ├── app/
│   │   ├── auth/
│   │   │   └── login/       # Login page component
│   │   ├── dashboard/
│   │   │   ├── dashboard.ts/html         # Shell layout (sidebar + header)
│   │   │   └── components/
│   │   │       ├── dashboard-home/       # Stats & activity overview
│   │   │       ├── users/                # User list & detail views
│   │   │       │   └── components/
│   │   │       │       ├── user-list/
│   │   │       │       └── user-details/
│   │   │       ├── instructors/          # Instructor application review
│   │   │       ├── courses/              # Course review & status management
│   │   │       │   └── components/
│   │   │       │       ├── course-list/
│   │   │       │       └── course-details/
│   │   │       └── ai-sources/           # AI learning source management
│   │   ├── services/
│   │   │   ├── admin-api.service.ts      # All admin API calls
│   │   │   ├── auth.service.ts           # Login, logout, token management
│   │   │   ├── auth.guard.ts             # Route protection
│   │   │   └── auth.interceptor.ts       # Token injection & auto-refresh
│   │   ├── shared/
│   │   │   └── components/
│   │   │       ├── dropdown/             # Reusable dropdown component
│   │   │       └── spinner/              # Loading spinner component
│   │   ├── app.routes.ts                 # Route definitions
│   │   ├── app.config.ts                 # App providers & interceptors
│   │   └── app.ts                        # Root component
│   ├── styles.css                        # Global styles (Tailwind import)
│   ├── main.ts                           # Bootstrap entry point
│   └── index.html                        # HTML shell
├── angular.json                          # Angular CLI configuration
├── tsconfig.json                         # TypeScript configuration
├── package.json                          # Dependencies & scripts
├── .prettierrc                           # Prettier formatting rules
└── .postcssrc.json                       # PostCSS / Tailwind config
```

---

## Getting Started

### Prerequisites

- **Node.js** ≥ 20.x
- **npm** ≥ 11.x (or use `corepack enable` to match the project's `packageManager` field)
- **Angular CLI** ≥ 21.x (installed globally or via `npx`)

### Installation

```bash
# Clone the repository
git clone https://github.com/iAhmadMahmoud/GRO-Dashboard.git
cd GRO-Dashboard

# Install dependencies
npm install
```

### Environment Configuration

The API base URL is configured in [`src/environments/environment.ts`](src/environments/environment.ts):

```typescript
export const environment = {
  production: true,
  apiUrl: 'https://smartadaptivelearningplatform.runasp.net/api'
};
```

To target a local backend, create an `environment.development.ts` file and update the `apiUrl` accordingly.

### Running the App

```bash
# Start the development server
ng serve
# or
npm start
```

Navigate to **`http://localhost:4200/`**. The app will automatically reload on file changes.

---

## Architecture

### Authentication Flow

```mermaid
sequenceDiagram
    participant User
    participant LoginPage
    participant AuthService
    participant API
    participant Interceptor

    User->>LoginPage: Enter credentials
    LoginPage->>AuthService: login(email, password)
    AuthService->>API: POST /auth/login
    API-->>AuthService: { accessToken, refreshToken, user data }
    AuthService->>AuthService: Store tokens in localStorage
    AuthService-->>LoginPage: Success
    LoginPage->>User: Redirect to /dashboard

    Note over Interceptor: On subsequent requests
    Interceptor->>Interceptor: Attach Bearer token
    Interceptor->>API: Authorized request

    Note over Interceptor: On 401 response
    Interceptor->>AuthService: refreshToken()
    AuthService->>API: POST /auth/refresh
    API-->>AuthService: New tokens
    Interceptor->>API: Retry original request
```

- **`AuthService`** manages JWT tokens (access + refresh) and user profile data via Angular Signals.
- **`authInterceptor`** automatically attaches `Bearer` tokens to outgoing requests and handles transparent token refresh with request queuing when a 401 is received.
- **`authGuard`** protects all `/dashboard/**` routes, redirecting unauthenticated users to `/login`.
- The interceptor also unwraps API responses that follow the `{ success, data, message }` envelope pattern.

### Routing & Lazy Loading

All feature components are **lazy-loaded** via dynamic `import()` for optimal bundle splitting:

| Route                  | Component              | Guard       |
| ---------------------- | ---------------------- | ----------- |
| `/`                    | → Redirect to `/dashboard` | —       |
| `/login`               | `LoginComponent`       | —           |
| `/dashboard`           | `DashboardComponent` (shell) | `authGuard` |
| `/dashboard/home`      | `DashboardHomeComponent` | `authGuard` |
| `/dashboard/users`     | `UsersComponent`       | `authGuard` |
| `/dashboard/instructors` | `InstructorsComponent` | `authGuard` |
| `/dashboard/courses`   | `CoursesComponent`     | `authGuard` |
| `/dashboard/ai-sources` | `AiSourcesComponent`  | `authGuard` |

### State Management

The app uses **Angular Signals** (`signal()` and `computed()`) for reactive state throughout — no external state management library required. Each component manages its own local state with signals, and the `AuthService` exposes shared state (user info, auth status) as signals consumed across the app.

---

## Available Scripts

| Command           | Description                                          |
| ----------------- | ---------------------------------------------------- |
| `npm start`       | Start the development server (`ng serve`)            |
| `npm run build`   | Build for production into `dist/`                    |
| `npm run watch`   | Build in watch mode (development config)             |
| `npm test`        | Run unit tests with Vitest                           |

---

## API Integration

The dashboard communicates with the backend through **`AdminApiService`**, which centralizes all admin API calls:

| Endpoint                                 | Method   | Description                           |
| ---------------------------------------- | -------- | ------------------------------------- |
| `/admin/dashboard/stats`                 | `GET`    | Platform-wide statistics              |
| `/admin/activities`                      | `GET`    | Recent activity feed                  |
| `/admin/users`                           | `GET`    | Paginated user list with filters      |
| `/admin/users/:id`                       | `GET`    | User detail profile                   |
| `/admin/users/bulk-email`                | `POST`   | Send email to selected users          |
| `/admin/courses`                         | `GET`    | Paginated course list with filters    |
| `/admin/courses/:id`                     | `GET`    | Course detail with modules & lectures |
| `/admin/courses/:id/status`              | `PATCH`  | Update course review status           |
| `/admin/ai-sources`                      | `GET`    | Paginated AI source list              |
| `/admin/ai-sources/:id`                  | `PATCH`  | Update AI source URL & type           |
| `/instructorapplications/dashboard`      | `GET`    | Instructor applications list          |
| `/instructorapplications/:id`            | `GET`    | Instructor application detail         |
| `/instructorapplications/:id/decision`   | `PUT`    | Approve or reject an instructor       |
| `/auth/login`                            | `POST`   | Admin login                           |
| `/auth/refresh`                          | `POST`   | Refresh access token                  |

All endpoints are prefixed with the `apiUrl` from the environment configuration.

---

## Contributing

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add some amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

---

<p align="center">
  Built with ❤️ using <a href="https://angular.dev">Angular</a> for the <strong>Smart Adaptive Learning Platform</strong>
</p>
