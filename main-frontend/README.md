<p align="center">
  <img src="public/AILogo.png" alt="GRO Logo" width="200" />
</p>

<h1 align="center">GRO — Smart Adaptive Learning Platform</h1>

<p align="center">
  An AI-powered e-learning platform that delivers personalized learning roadmaps, smart assessments, and an interactive course marketplace — all built with Angular 21.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Angular-21-dd0031?logo=angular&logoColor=white" alt="Angular 21" />
  <img src="https://img.shields.io/badge/TypeScript-5.9-3178c6?logo=typescript&logoColor=white" alt="TypeScript" />
  <img src="https://img.shields.io/badge/TailwindCSS-4-06b6d4?logo=tailwindcss&logoColor=white" alt="Tailwind CSS" />
  <img src="https://img.shields.io/badge/PWA-Enabled-5a0fc8?logo=pwa&logoColor=white" alt="PWA" />
  <img src="https://img.shields.io/badge/License-MIT-green" alt="License" />
</p>

---

## 📖 Table of Contents

- [Overview](#overview)
- [Key Features](#key-features)
- [Tech Stack](#tech-stack)
- [Project Architecture](#project-architecture)
- [Getting Started](#getting-started)
- [Available Scripts](#available-scripts)
- [Environment Configuration](#environment-configuration)
- [Project Structure](#project-structure)
- [API Integration](#api-integration)
- [Contributing](#contributing)
- [License](#license)

---

## Overview

**GRO** is a graduation-project frontend application for a Smart Adaptive Learning Platform. It connects to a .NET backend API to offer students a fully personalized learning experience — from AI-generated roadmaps and skill assessments to an integrated course marketplace with checkout and certification.

The platform analyzes each student's skill level through smart tests, then generates a tailored multi-phase learning roadmap complete with course recommendations, phase exams, and a final certification exam.

---

## Key Features

### 🤖 AI-Powered Learning
| Feature | Description |
|---|---|
| **Smart Assessment Test** | Evaluates student skill level across selected tracks before generating a roadmap |
| **AI-Generated Roadmaps** | Multi-phase learning paths with specific topics, estimated time, and learning advice per phase |
| **AI Course Tutor** | In-lesson AI chat that can summarize content, generate quizzes, draw mind maps, and answer questions |
| **AI Assistant** | General-purpose AI assistant page for learning support |

### 📚 Course Marketplace
| Feature | Description |
|---|---|
| **Course Catalog & Search** | Browse, filter, and search courses by category with advanced filters |
| **Course Details** | Rich course pages with video player (HLS streaming), ratings, reviews, and related courses |
| **Shopping Cart & Checkout** | Full e-commerce flow with promo codes and payment integration |
| **Wishlist** | Save courses for later |

### 🗺️ Roadmap System
| Feature | Description |
|---|---|
| **Personalized Roadmaps** | AI-generated multi-step learning paths with platform + external course recommendations |
| **Phase Assessments** | Quizzes at the end of each phase to validate learning |
| **Final Exam** | Comprehensive exam upon completing all phases |
| **Completion & Certification** | Downloadable PDF certificates with shareable links |
| **Test Review** | Detailed review of exam answers after submission |

### 👤 User Management
| Feature | Description |
|---|---|
| **Authentication** | Email/password registration, login, Google OAuth, email verification (OTP), and password reset |
| **Profile Management** | View/edit profile, notifications, payment methods, and subscription plans |
| **My Learning** | Dashboard with enrolled courses, saved items, learning paths, and archived content |

### 👨‍🏫 Instructor Portal
| Feature | Description |
|---|---|
| **Dashboard** | Instructor analytics with stats cards and activity logs |
| **Course Management** | Upload and manage courses with detailed course editing |
| **Identity Verification** | Instructor onboarding with identity verification flow |
| **Earnings** | Track instructor earnings and revenue |

### 🔧 Platform Features
| Feature | Description |
|---|---|
| **Progressive Web App (PWA)** | Service worker enabled for offline support and installability |
| **Offline Mode** | Dedicated offline page with automatic redirect when connectivity is lost |
| **View Transitions** | Smooth page transitions using Angular's View Transitions API |
| **JWT Auth with Refresh** | Automatic token refresh via HTTP interceptor |
| **Lazy Loading** | All feature modules are lazy-loaded for optimal performance |

---

## Tech Stack

| Layer | Technology |
|---|---|
| **Framework** | [Angular 21](https://angular.dev/) (Standalone Components) |
| **Language** | [TypeScript 5.9](https://www.typescriptlang.org/) |
| **Styling** | [Tailwind CSS 4](https://tailwindcss.com/) + PostCSS |
| **State Management** | Angular Signals |
| **Routing** | Angular Router with lazy-loaded routes, guards, and view transitions |
| **HTTP** | Angular HttpClient with functional interceptors |
| **Auth** | JWT (access + refresh tokens) + Google OAuth |
| **Video Streaming** | [HLS.js](https://github.com/video-dev/hls.js) |
| **Markdown Rendering** | [Marked](https://marked.js.org/) |
| **PDF Generation** | [jsPDF](https://github.com/parallax/jsPDF) + [html2canvas](https://html2canvas.hertzen.com/) |
| **Notifications** | [ngx-toastr](https://github.com/scttcper/ngx-toastr) |
| **Testing** | [Vitest](https://vitest.dev/) |
| **PWA** | Angular Service Worker |
| **Code Formatting** | [Prettier](https://prettier.io/) |

---

## Project Architecture

The project follows a **feature-based modular architecture** with clear separation of concerns:

```
src/app/
├── core/               # Singleton services, guards, interceptors, and models
│   ├── guards/         # Route guards (auth)
│   ├── interceptors/   # HTTP interceptors (auth, loading)
│   ├── models/         # TypeScript interfaces & types
│   └── services/       # Application-wide services
├── features/           # Feature modules (lazy-loaded)
│   ├── auth/           # Sign in, sign up, forgot password, email verification
│   ├── home/           # Landing page with highlights, FAQs, trending courses
│   ├── search/         # Course search with filters
│   ├── course-details/ # Course page with video, ratings, AI tutor
│   ├── smart-test/     # Skill assessment flow (track selection → quiz)
│   ├── roadmap/        # AI roadmap viewer, phase exams, completion
│   ├── my-learning/    # Enrolled courses, saved, learning paths, archived
│   ├── my-courses/     # Student course list
│   ├── instructor/     # Instructor dashboard, upload, course management
│   ├── checkout/       # Cart, payment, promo codes
│   ├── certificate/    # Certificate viewer with PDF download & sharing
│   ├── profile/        # User profile, notifications, payment, plans
│   ├── ai-assistant/   # General AI assistant page
│   ├── earnings/       # Instructor earnings
│   ├── overview/       # Platform overview
│   ├── offline/        # Offline fallback page
│   └── not-found/      # 404 page
├── layouts/            # Page layouts (main, auth, navbar, footer)
└── shared/             # Reusable UI components
    └── ui/             # Course cards, quiz components, filters, mind maps, etc.
```

---

## Getting Started

### Prerequisites

- **Node.js** ≥ 18.x
- **npm** ≥ 10.x
- **Angular CLI** ≥ 21.x

### Installation

1. **Clone the repository**

   ```bash
   git clone https://github.com/MohamedMahmoudHasan/GRO-Smart-Adaptive-Learning-Platform.git
   cd GRO-Smart-Adaptive-Learning-Platform
   ```

2. **Install dependencies**

   ```bash
   npm install
   ```

3. **Configure environment** (see [Environment Configuration](#environment-configuration))

4. **Start the development server**

   ```bash
   ng serve
   ```

5. **Open your browser** at [`http://localhost:4200`](http://localhost:4200)

---

## Available Scripts

| Command | Description |
|---|---|
| `npm start` / `ng serve` | Start the development server on `localhost:4200` |
| `npm run build` / `ng build` | Build the production bundle (output in `dist/`) |
| `npm run watch` | Build in watch mode for development |
| `npm test` / `ng test` | Run unit tests with Vitest |

---

## Environment Configuration

Environment files are located in `src/environments/`:

| File | Purpose |
|---|---|
| `environment.ts` | Production environment |
| `environment.development.ts` | Development environment (auto-swapped via `angular.json`) |

### Configuration Properties

```typescript
export const environment = {
  baseUrl: 'https://your-api-domain.com/api',   // Backend API base URL
  googleClientId: 'your-google-client-id',       // Google OAuth client ID
};
```

> **Note**: The `environment.development.ts` file is automatically used during `ng serve` via the file replacement configuration in `angular.json`.

---

## Project Structure

```
GRO-Smart-Adaptive-Learning-Platform/
├── public/                     # Static assets (images, icons, SVGs)
│   ├── assets/                 # Additional asset files
│   ├── images/                 # Image assets
│   └── favicon.ico             # App favicon
├── src/
│   ├── app/
│   │   ├── app.ts              # Root component
│   │   ├── app.config.ts       # Application configuration & providers
│   │   ├── app.routes.ts       # Top-level route definitions
│   │   ├── core/               # Core module (services, guards, interceptors, models)
│   │   ├── features/           # Feature modules
│   │   ├── layouts/            # Layout components
│   │   └── shared/             # Shared/reusable UI components
│   ├── environments/           # Environment configuration files
│   ├── styles.css              # Global styles
│   ├── main.ts                 # Application entry point
│   └── index.html              # HTML entry point
├── angular.json                # Angular workspace configuration
├── package.json                # Dependencies and scripts
├── tsconfig.json               # TypeScript configuration
├── ngsw-config.json            # Service Worker (PWA) configuration
├── .postcssrc.json             # PostCSS configuration (Tailwind)
└── .prettierrc                 # Prettier code formatting rules
```

---

## API Integration

The frontend communicates with a **.NET backend API** via RESTful endpoints. Key API domains include:

| Domain | Endpoints |
|---|---|
| **Auth** | `/Auth/login`, `/Auth/register`, `/Auth/google-login`, `/Auth/refresh`, `/Auth/logout`, `/Auth/forgot-password`, `/Auth/reset-password`, `/Auth/confirm-email` |
| **Courses** | Course listing, details, enrollment, progress tracking |
| **Roadmaps** | `/Roadmaps`, `/Roadmaps/{id}`, phase exams, final exams, submission |
| **Certificates** | Generation and download for course and roadmap completion |
| **Lectures** | Lecture details, AI summaries, mind maps, quiz questions |
| **Chat** | AI-powered Q&A per lecture |
| **Cart & Checkout** | Shopping cart, promo codes, payment processing |
| **Profile** | User profile CRUD, notifications, payment methods, plans |
| **Categories** | Course category listings |
| **Wishlist** | Save/unsave courses |

Authentication is handled via **JWT Bearer tokens** with automatic refresh through an HTTP interceptor.

---

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

---

## License

This project is licensed under the MIT License.

---

<p align="center">
  Built with ❤️ by the <strong>GRO Team</strong>
</p>
