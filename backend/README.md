<p align="center">
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 10" />
  <img src="https://img.shields.io/badge/ASP.NET_Core-Web_API-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt="ASP.NET Core" />
  <img src="https://img.shields.io/badge/Entity_Framework-Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt="EF Core" />
  <img src="https://img.shields.io/badge/SQL_Server-Database-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" alt="SQL Server" />
  <img src="https://img.shields.io/badge/License-MIT-green?style=for-the-badge" alt="MIT License" />
</p>

# 🎓 Smart Adaptive Learning Platform

> A full-featured, AI-powered e-learning platform backend built with **ASP.NET Core 10 Web API**. The platform delivers personalized learning experiences through adaptive AI roadmaps, intelligent content recommendations, auto-generated exams, and a complete course marketplace — from enrollment to certification.

---

## 📋 Table of Contents

- [Overview](#-overview)
- [Key Features](#-key-features)
- [Architecture](#-architecture)
- [Tech Stack](#-tech-stack)
- [Project Structure](#-project-structure)
- [Getting Started](#-getting-started)
- [Configuration](#-configuration)
- [API Endpoints](#-api-endpoints)
- [CI/CD Pipeline](#-cicd-pipeline)
- [User Roles](#-user-roles)
- [License](#-license)

---

## 🔭 Overview

**Smart Adaptive Learning Platform** is a backend REST API that powers a modern e-learning ecosystem. It supports three user roles — **Students**, **Instructors**, and **Admins** — each with tailored capabilities. The platform leverages AI services (Google Gemini, AWS Bedrock, Whisper.net) and vector search (Qdrant) to provide intelligent, personalized learning paths.

### What makes it _smart_?

| Capability | Description |
|---|---|
| 🤖 **AI-Powered Roadmaps** | Personalized learning paths generated via LLMs based on student interests and performance |
| 📝 **Auto-Generated Exams** | AI creates phase-specific exam questions with detailed performance reports |
| 🔍 **Semantic Search** | Vector embeddings (Qdrant + HuggingFace) enable content-aware lecture search |
| 💬 **AI Chat Assistant** | Context-aware chat for course Q&A using RAG (Retrieval-Augmented Generation) |
| 🎙️ **Speech-to-Text** | Automatic lecture transcription via Whisper.net for accessibility and search |

---

## ✨ Key Features

### 📚 Course Management
- Full CRUD for courses with modules, lectures, and tags
- Multi-level courses (Beginner → Advanced) in multiple languages
- Draft/publish workflow with admin review & approval
- Course ratings, reviews, and prerequisites
- Video lectures with automatic transcription (FFmpeg + Whisper.net)
- Coupon codes and discount management

### 👨‍🎓 Student Experience
- Personalized AI-generated learning roadmaps
- Course enrollment with progress tracking (course + lesson level)
- AI-powered exam generation with performance analytics
- Wishlist and shopping cart
- Course certificates upon completion
- Roadmap certificates with activity logging

### 👨‍🏫 Instructor Tools
- Instructor application and screening workflow
- Instructor dashboard with analytics
- Instructor wallet with withdrawal requests
- Payment method management
- Profile management with customizable bio

### 🛡️ Admin Panel
- User management (view, update, ban)
- Course review and approval pipeline
- AI source management for content generation
- Platform-wide dashboard and activity logs

### 💳 Payments & Commerce
- **Stripe** integration for secure checkout
- Instructor wallet and earnings tracking
- Withdrawal request processing

### 🔐 Authentication & Security
- JWT-based authentication with refresh tokens
- Google OAuth 2.0 sign-in
- Email OTP verification
- Role-based authorization (Student, Instructor, Admin)

### ☁️ Cloud & Media
- **Cloudinary** for image and media uploads
- Static file serving via `wwwroot`
- FFmpeg for video processing

---

## 🏗 Architecture

The solution follows a **Clean / N-Tier Architecture** with clear separation of concerns:

```
┌──────────────────────────────────────────────────────┐
│                    API Layer                          │
│            (Controllers, Middleware, Config)          │
├──────────────────────────────────────────────────────┤
│               Business Logic Layer (BLL)             │
│     (Services, DTOs, Validation, Settings, Seed)     │
├──────────────────────────────────────────────────────┤
│               Data Access Layer (DAL)                │
│  (EF Core DbContext, Repositories, Unit of Work,     │
│   Models, Migrations, Configurations)                │
├──────────────────────────────────────────────────────┤
│                   Common Layer                       │
│        (Pagination, Filtering, Result Types)         │
└──────────────────────────────────────────────────────┘
```

### Design Patterns Used

| Pattern | Where |
|---|---|
| **Repository Pattern** | `DAL/Repositories/` — 23 domain-specific repositories |
| **Unit of Work** | `DAL/UnitOfWork/` — transaction management across repositories |
| **Generic Repository** | `DAL/Repositories/Generic/` — base CRUD operations |
| **DTO Pattern** | `BLL/DTOs/` — request/response data transfer objects |
| **Service Layer** | `BLL/Services/` — 31 service modules |
| **FluentValidation** | `BLL/Validation/` — request validation rules |
| **Options Pattern** | `BLL/Settings/` — strongly-typed configuration |

---

## 🛠 Tech Stack

### Core Framework
| Technology | Version | Purpose |
|---|---|---|
| .NET | 10.0 | Runtime |
| ASP.NET Core | 10.0 | Web API framework |
| Entity Framework Core | 10.0.9 | ORM & database migrations |
| SQL Server | — | Relational database |

### Authentication & Identity
| Package | Purpose |
|---|---|
| ASP.NET Core Identity | User management & roles |
| JWT Bearer Authentication | Token-based auth |
| Google.Apis.Auth | Google OAuth 2.0 |

### AI & Machine Learning
| Package | Purpose |
|---|---|
| AWSSDK.BedrockRuntime | AWS Bedrock AI models |
| Google Gemini API | LLM for roadmaps, chat, exams |
| Qdrant.Client | Vector database for semantic search |
| HuggingFace API | Text embeddings |
| Whisper.net | Speech-to-text transcription |

### Payments & Email
| Package | Purpose |
|---|---|
| Stripe.net | Payment processing |
| MailKit | SMTP email sending |
| Resend | Transactional emails |

### Media & Processing
| Package | Purpose |
|---|---|
| CloudinaryDotNet | Cloud media storage |
| Xabe.FFmpeg | Video processing & conversion |

### Infrastructure
| Package | Purpose |
|---|---|
| Hangfire | Background job processing |
| FluentValidation | Input validation |
| Scalar.AspNetCore | API documentation UI |
| Newtonsoft.Json | JSON serialization |
| Polly (via `Microsoft.Extensions.Http.Polly`) | HTTP resilience & retry policies |

---

## 📁 Project Structure

```
Smart-Adaptive-Learning-Platform/
│
├── 📄 Smart Adaptive Learning Platform.slnx    # Solution file
├── 📄 LICENSE.txt                               # MIT License
├── 📄 README.md                                 # This file
│
├── 🔷 SmartAdaptiveLearningPlatform.API/        # Presentation Layer
│   ├── Controllers/                             # 28 API controllers
│   │   ├── AuthController.cs                    # Login, Register, Google OAuth
│   │   ├── AccountController.cs                 # Profile management
│   │   ├── CoursesController.cs                 # Course CRUD & publishing
│   │   ├── LecturesController.cs                # Lecture management & transcription
│   │   ├── ModulesController.cs                 # Course module management
│   │   ├── EnrollmentsController.cs             # Student enrollments
│   │   ├── CartController.cs                    # Shopping cart
│   │   ├── WishlistController.cs                # Wishlist
│   │   ├── RoadmapsController.cs                # AI learning roadmaps
│   │   ├── ExamsController.cs                   # AI-generated exams
│   │   ├── AIController.cs                      # AI chat assistant
│   │   ├── ChatController.cs                    # Chat history
│   │   ├── CertificatesController.cs            # Certificates
│   │   ├── WalletsController.cs                 # Instructor wallets
│   │   ├── CategoriesController.cs              # Course categories
│   │   ├── CourseReviewsController.cs           # Ratings & reviews
│   │   ├── InstructorApplicationsController.cs  # Become an instructor
│   │   ├── InstructorProfilesController.cs      # Instructor profiles
│   │   ├── InstructorDashboardController.cs     # Instructor analytics
│   │   ├── AdminCoursesController.cs            # Admin course management
│   │   ├── AdminUsersController.cs              # Admin user management
│   │   ├── AdminDashboardController.cs          # Admin analytics
│   │   ├── AdminActivitiesController.cs         # Admin activity logs
│   │   ├── AdminAiSourcesController.cs          # Admin AI source management
│   │   ├── PerformancesController.cs            # Student performance
│   │   ├── StudentProgressController.cs         # Progress tracking
│   │   └── TagsController.cs                    # Course tags
│   ├── Properties/                              # Launch settings
│   ├── wwwroot/                                 # Static files
│   ├── Program.cs                               # Application entry point
│   ├── appsettings.json                         # Configuration
│   └── appsettings.Development.json             # Dev configuration
│
├── 🔶 SmartAdaptiveLearningPlatform.BLL/        # Business Logic Layer
│   ├── Services/                                # 31 service modules
│   │   ├── AIEngine/                            # Core AI orchestration
│   │   ├── Auth/                                # Authentication logic
│   │   ├── Course/                              # Course business rules
│   │   ├── Enrollment/                          # Enrollment logic
│   │   ├── Roadmap/                             # AI roadmap generation
│   │   ├── Chat/                                # AI chat service
│   │   ├── ExamService/                         # AI exam generation
│   │   ├── Embedding/                           # Vector embedding service
│   │   ├── Lecture/                              # Lecture management
│   │   ├── Module/                              # Module management
│   │   ├── Wallet/                              # Payment & wallet logic
│   │   ├── Cloudinary/                          # Media upload service
│   │   ├── Email/                               # Email service
│   │   ├── Token/                               # JWT token service
│   │   ├── Dashboard/                           # Analytics aggregation
│   │   ├── InstructorApplication/               # Application workflow
│   │   ├── InstructorScreening/                 # AI screening
│   │   ├── CertificateCourse/                   # Certificate generation
│   │   └── ...                                  # Additional services
│   ├── DTOs/                                    # Data Transfer Objects
│   ├── Validation/                              # FluentValidation rules
│   ├── Settings/                                # Configuration classes
│   ├── Constants/                               # Application constants
│   └── Seed/                                    # Role seeder
│
├── 🔵 SmartAdaptiveLearningPlatform.DAL/        # Data Access Layer
│   ├── Data/
│   │   ├── Models/                              # 37 entity models
│   │   ├── Context/                             # EF Core DbContext
│   │   ├── Configuaration/                      # Entity configurations
│   │   └── Enums/                               # Domain enumerations
│   ├── Repositories/                            # 23 repositories + generic
│   ├── UnitOfWork/                              # Unit of Work pattern
│   ├── Migrations/                              # EF Core migrations
│   └── ServiceExtension/                        # DI registration
│
├── 🟢 SmartAdaptiveLearningPlatform.Common/     # Shared Utilities
│   ├── Filtering/                               # Base & product filters
│   ├── Pagination/                              # Paged results & metadata
│   └── GeneralResult/                           # Standardized API responses
│
└── 📂 .github/
    └── workflows/
        └── main.yml                             # CI/CD pipeline
```

---

## 🚀 Getting Started

### Prerequisites

| Requirement | Minimum Version |
|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download) | 10.0 |
| [SQL Server](https://www.microsoft.com/en-us/sql-server) | 2019+ |
| [Git](https://git-scm.com/) | 2.x |

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/iAhmadMahmoud/Smart-Adaptive-Learning-Platform.git
   cd Smart-Adaptive-Learning-Platform
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Configure the application**
   
   Update `appsettings.json` in the API project (or use [User Secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets)) with your own credentials:
   ```bash
   cd SmartAdaptiveLearningPlatform.API
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:SmartAdaptiveLearningPlatform" "Your_Connection_String"
   dotnet user-secrets set "Jwt:SecretKey" "Your_JWT_Secret_Key"
   ```

4. **Apply database migrations**
   
   Migrations are applied automatically on startup via `db.Database.MigrateAsync()`. Alternatively, apply manually:
   ```bash
   dotnet ef database update --project SmartAdaptiveLearningPlatform.DAL --startup-project SmartAdaptiveLearningPlatform.API
   ```

5. **Run the application**
   ```bash
   dotnet run --project SmartAdaptiveLearningPlatform.API
   ```

6. **Access the API documentation**
   
   Open your browser and navigate to:
   - **Scalar API Docs**: `https://localhost:<port>/scalar/v1`
   - **OpenAPI Spec**: `https://localhost:<port>/openapi/v1.json`
   - **Hangfire Dashboard**: `https://localhost:<port>/hangfire`

---

## ⚙️ Configuration

The application uses the following configuration sections in `appsettings.json`:

| Section | Description |
|---|---|
| `ConnectionStrings` | SQL Server connection string |
| `Jwt` | Secret key, issuer, audience, token duration |
| `GoogleAuth` | Google OAuth 2.0 Client ID |
| `Stripe` | Secret key, publishable key, webhook secret |
| `Smtp` | SMTP host, port, credentials |
| `Cloudinary` | Cloud name, API key, API secret |
| `Gemini` | API key and model name for Google Gemini |
| `Qdrant` | Host, port, API key, collection config |
| `HuggingFace` | API token for embedding models |
| `Cors` | Allowed frontend origins |
| `Frontend` | Frontend base URL for email links |

> **⚠️ Important**: For production, always use **User Secrets** or environment variables. Never commit sensitive credentials to source control.

---

## 🔌 API Endpoints

The API exposes **28 controllers** organized by domain:

### Authentication & Account
| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/api/auth/register` | Register a new user |
| `POST` | `/api/auth/login` | Email/password login |
| `POST` | `/api/auth/google` | Google OAuth sign-in |
| `GET` | `/api/account/profile` | Get current user profile |

### Courses
| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/courses` | Browse courses (paginated, filtered) |
| `POST` | `/api/courses` | Create a new course |
| `PUT` | `/api/courses/{id}` | Update a course |
| `DELETE` | `/api/courses/{id}` | Delete a course |

### Learning
| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/api/enrollments` | Enroll in a course |
| `GET` | `/api/student-progress` | Track learning progress |
| `GET` | `/api/roadmaps` | Get AI-generated roadmaps |
| `POST` | `/api/exams` | Generate AI exam |
| `GET` | `/api/certificates` | View earned certificates |

### AI Features
| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/api/ai/chat` | Chat with AI assistant |
| `GET` | `/api/chat` | Retrieve chat history |

### Commerce
| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/cart` | View shopping cart |
| `POST` | `/api/cart` | Add item to cart |
| `GET` | `/api/wishlist` | View wishlist |
| `GET` | `/api/wallets` | Instructor wallet |

### Admin
| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/admin/dashboard` | Platform analytics |
| `GET` | `/api/admin/users` | Manage users |
| `GET` | `/api/admin/courses` | Review & approve courses |
| `GET` | `/api/admin/activities` | Activity logs |

> 📖 For the complete API reference, visit the **Scalar API Docs** at `/scalar/v1` when the app is running.

---

## 🔄 CI/CD Pipeline

The project includes a **GitHub Actions** workflow (`.github/workflows/main.yml`) that runs on every push:

```
Push → Checkout → Setup .NET 10 → Restore → Build → Publish → Test → Deploy
```

| Step | Action |
|---|---|
| **Build** | `dotnet build --configuration Release` |
| **Publish** | `dotnet publish --runtime win-x86` |
| **Test** | `dotnet test` |
| **Deploy** | WebDeploy to MonsterASP.NET hosting |

---

## 👥 User Roles

| Role | Capabilities |
|---|---|
| 🎒 **Student** | Browse/enroll in courses, track progress, AI roadmaps, exams, certificates, cart, wishlist |
| 🎓 **Instructor** | Create/manage courses & lectures, view dashboard analytics, manage wallet & withdrawals |
| 🛡️ **Admin** | Manage users, review/approve courses, manage AI sources, view platform analytics |

Roles are automatically seeded on application startup via `RoleSeeder`.

---

## 📄 License

This project is licensed under the **MIT License** — see the [LICENSE.txt](LICENSE.txt) file for details.

---

<p align="center">
  Built with ❤️ using <strong>.NET 10</strong> & <strong>AI</strong>
</p>