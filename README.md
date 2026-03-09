# 🎓 School Exam Management System

> A full-stack **ASP.NET Core 9** web application for managing school exams, built with **Clean Architecture**, **JWT Authentication**, and a **Role-Based Access Control (RBAC)** system for Admins, Teachers, and Students.

---

## 📋 Table of Contents

- [Overview](#-overview)
- [Features](#-features)
- [Architecture](#-architecture)
- [Tech Stack](#-tech-stack)
- [Project Structure](#-project-structure)
- [Database Schema](#-database-schema)
- [API Endpoints](#-api-endpoints)
- [Getting Started](#-getting-started)
  - [Prerequisites](#prerequisites)
  - [Database Setup](#database-setup)
  - [Running the Application](#running-the-application)
- [User Roles & Permissions](#-user-roles--permissions)
- [Screenshots](#-screenshots)
- [Contributing](#-contributing)

---

## 🌟 Overview

The **School Exam Management System** is a comprehensive platform that digitizes the entire academic examination lifecycle — from exam creation and question management to student submission and result reporting. It features a dual-layer architecture:

- **`JWT.API`** — A RESTful Web API backend secured with **JWT Bearer tokens**, documented with **Swagger/OpenAPI**.
- **`JWT.Web`** — An **ASP.NET Core MVC** frontend that consumes the API, using **Cookie-based session authentication** for a seamless browser experience.

Both layers share the same **Domain**, **Application**, and **Infrastructure** projects, following **Clean Architecture** principles.

---

## ✨ Features

### 👨‍💼 Admin
- Full user management (Create, Read, Delete, Assign Roles)
- Create and manage **Subjects** and **Classes**
- Assign **Teachers** to subjects/classes
- Enroll **Students** in classes
- Publish / Unpublish exams globally
- View system-wide dashboard stats

### 👨‍🏫 Teacher
- Personal dashboard with assigned classes and subjects
- Create and manage **Questions** (per subject)
- Create, publish, and track **Exams**
- View detailed results per exam and per class
- Update student marks manually

### 👨‍🎓 Student
- Personal dashboard with upcoming and available exams
- Take exams with a timed interface
- Submit answers and view auto-graded results
- Access a full **marksheet** with subject-wise breakdown
- Track performance history and percentage

### 🔐 Authentication
- **Register** and **Login** with email and password
- Passwords stored as **BCrypt hashes**
- JWT tokens with **Role claims** for secure, stateless authorization
- 2-hour token expiry with automatic session management

---

## 🏗️ Architecture

This project follows **Clean Architecture** (Onion Architecture), ensuring clear separation of concerns and high testability.

```
┌─────────────────────────────────────┐
│         Presentation Layer          │
│   JWT.API  (REST API + Swagger)     │
│   JWT.Web  (MVC Frontend)           │
├─────────────────────────────────────┤
│         Application Layer           │
│   JWT.Application                   │
│   (Services, DTOs, Interfaces)      │
├─────────────────────────────────────┤
│          Domain Layer               │
│   JWT.Domain                        │
│   (Entities, Enums)                 │
├─────────────────────────────────────┤
│       Infrastructure Layer          │
│   JWT.Infrastructure                │
│   (EF Core, Repositories, JWT)      │
└─────────────────────────────────────┘
```

**Dependency flow:** `API/Web` → `Application` → `Domain` ← `Infrastructure`

---

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| **Backend Framework** | ASP.NET Core 9.0 |
| **Frontend Framework** | ASP.NET Core MVC (Razor Views) |
| **ORM** | Entity Framework Core 9.0 |
| **Database** | Microsoft SQL Server |
| **Authentication** | JWT Bearer (API) + Cookie Auth (Web) |
| **Authorization** | Role-Based Access Control (RBAC) |
| **API Documentation** | Swagger / OpenAPI (Swashbuckle) |
| **Password Hashing** | BCrypt.Net |
| **HTTP Client** | Named HttpClient (API consumer) |
| **Migrations** | EF Core Code-First Migrations |
| **Architecture** | Clean Architecture (Domain-Driven) |

---

## 📁 Project Structure

```
JWT/
├── JWT.sln                         # Solution file
├── README.md
├── CreateDatabase.sql              # Raw SQL script for manual DB setup
├── DATABASE_SETUP_GUIDE.md         # Database setup instructions
│
├── JWT.Domain/                     # Core business entities & enums
│   ├── Entities/
│   │   ├── User.cs
│   │   ├── Student.cs
│   │   ├── Exam.cs
│   │   ├── Question.cs
│   │   ├── ExamQuestion.cs
│   │   ├── Result.cs
│   │   ├── StudentAnswer.cs
│   │   ├── Class.cs
│   │   ├── Subject.cs
│   │   ├── StudentClass.cs
│   │   └── TeacherSubject.cs
│   └── Enums/
│       ├── UserRole.cs             # Admin=1, Student=2, Teacher=3
│       └── QuestionType.cs
│
├── JWT.Application/                # Business logic, DTOs, service interfaces
│   ├── DTOs/
│   │   ├── Auth/                   # LoginDto, RegisterDto
│   │   ├── Admin/                  # CreateUserDto, CreateSubjectDto, etc.
│   │   ├── Teacher/                # CreateQuestionDto, CreateTeacherExamDto
│   │   ├── Student/                # SubmitExamDto
│   │   ├── Exam/                   # CreateExamDto, ExamDto
│   │   └── Result/                 # SubmitResultDto, ResultDto
│   ├── Interfaces/
│   │   ├── IAdminService.cs
│   │   ├── ITeacherService.cs
│   │   ├── IStudentService.cs
│   │   ├── IExamService.cs
│   │   ├── IResultService.cs
│   │   ├── IJwtService.cs
│   │   ├── IUserRepository.cs
│   │   ├── IExamRepository.cs
│   │   ├── IResultRepository.cs
│   │   └── INewRepositories.cs     # Subject, Class, Question, etc.
│   └── Services/
│       ├── AuthService.cs
│       ├── AdminService.cs
│       ├── TeacherService.cs
│       ├── StudentService.cs
│       ├── ExamService.cs
│       └── ResultService.cs
│
├── JWT.Infrastructure/             # Data access, repositories, JWT
│   ├── Persistence/
│   │   └── AppDbContext.cs         # EF Core DbContext with Fluent API config
│   ├── Repositories/
│   │   ├── UserRepository.cs
│   │   ├── ExamRepository.cs
│   │   ├── ResultRepository.cs
│   │   └── NewRepositories.cs      # Subject, Class, Question, TeacherSubject, etc.
│   ├── Security/
│   │   └── JwtService.cs           # JWT token generation (HMAC-SHA256)
│   └── Migrations/
│       └── 20260108115833_InitialCreate.cs
│
├── JWT.API/                        # REST API project
│   ├── Controllers/
│   │   ├── AuthController.cs       # POST /api/auth/login, /register
│   │   ├── AdminController.cs      # Admin-only endpoints
│   │   ├── TeacherController.cs    # Teacher-only endpoints
│   │   ├── StudentController.cs    # Student-only endpoints
│   │   ├── ExamController.cs       # Shared exam operations
│   │   └── QuestionController.cs   # Teacher question management
│   ├── Program.cs                  # DI, JWT, Swagger configuration
│   └── appsettings.json
│
└── JWT.Web/                        # MVC Frontend project
    ├── Controllers/
    │   ├── AccountController.cs    # Login, Register, Logout
    │   ├── AdminController.cs      # Admin dashboard & management views
    │   ├── TeacherController.cs    # Teacher dashboard & exam views
    │   ├── StudentController.cs    # Student dashboard & exam taking
    │   ├── ExamsController.cs      # Shared exam CRUD views
    │   ├── QuestionController.cs   # Question management views
    │   └── HomeController.cs
    ├── Views/                      # Razor views per controller
    ├── Services/
    │   ├── ApiService.cs           # HTTP client wrapper for API calls
    │   └── CurrentUserService.cs   # Reads user info from JWT claims
    ├── Models/                     # View models
    ├── Program.cs
    └── appsettings.json
```

---

## 🗄️ Database Schema

The system uses **11 database tables** managed via EF Core Code-First migrations:

| Table | Description |
|---|---|
| `Users` | All system users (Admin, Teacher, Student) |
| `Students` | Extended profile linked to a User |
| `Classes` | Classroom entities with assigned class teacher |
| `Subjects` | Academic subjects |
| `TeacherSubjects` | Many-to-many: Teachers ↔ Subjects ↔ Classes |
| `StudentClasses` | Many-to-many: Students ↔ Classes |
| `Questions` | MCQ / written questions per subject |
| `Exams` | Exam metadata (title, dates, marks, class, subject) |
| `ExamQuestions` | Many-to-many: Exams ↔ Questions |
| `Results` | Student exam results with score and percentage |
| `StudentAnswers` | Per-question answers linked to a Result |

---

## 🔌 API Endpoints

### Authentication (`/api/auth`)
| Method | Endpoint | Access | Description |
|---|---|---|---|
| `POST` | `/api/auth/login` | Public | Login and receive JWT token |
| `POST` | `/api/auth/register` | Public | Register a new user account |

### Admin (`/api/admin`) — Requires `Admin` role
| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/api/admin/users/create` | Create a new user |
| `GET` | `/api/admin/users/all` | List all users |
| `DELETE` | `/api/admin/users/{id}` | Delete a user |
| `PUT` | `/api/admin/users/{id}/role` | Update user role |
| `POST` | `/api/admin/subjects/create` | Create a subject |
| `GET` | `/api/admin/subjects/all` | List all subjects |
| `DELETE` | `/api/admin/subjects/{id}` | Delete a subject |
| `POST` | `/api/admin/classes/create` | Create a class |
| `GET` | `/api/admin/classes/all` | List all classes |
| `PUT` | `/api/admin/classes/{id}/teacher` | Assign class teacher |
| `GET` | `/api/admin/teachers` | List all teachers |
| `POST` | `/api/admin/teachers/assign-subject` | Assign teacher to subject |
| `GET` | `/api/admin/teachers/{id}/subjects` | Get teacher's subjects |
| `POST` | `/api/admin/students/enroll` | Enroll student in class |
| `GET` | `/api/admin/classes/{id}/students` | List students in class |
| `GET` | `/api/admin/exams/all` | List all exams |
| `PUT` | `/api/admin/exams/{id}/publish` | Publish an exam |
| `PUT` | `/api/admin/exams/{id}/unpublish` | Unpublish an exam |
| `GET` | `/api/admin/dashboard` | Admin dashboard stats |

### Teacher (`/api/teacher`) — Requires `Teacher` role
| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/teacher/dashboard` | Teacher dashboard |
| `POST` | `/api/teacher/questions/create` | Create a question |
| `GET` | `/api/teacher/questions/my` | Get teacher's questions |
| `GET` | `/api/teacher/questions/by-subject/{id}` | Questions by subject |
| `DELETE` | `/api/teacher/questions/{id}` | Delete a question |
| `POST` | `/api/teacher/exams/create` | Create an exam |
| `GET` | `/api/teacher/exams/my` | Get teacher's own exams |
| `GET` | `/api/teacher/exams/assigned` | Get assigned exams |
| `PUT` | `/api/teacher/exams/{id}/publish` | Publish own exam |
| `GET` | `/api/teacher/results/exam/{id}` | Results for an exam |
| `GET` | `/api/teacher/results/class/{id}` | Results for a class |
| `PUT` | `/api/teacher/results/{id}/marks` | Update student marks |
| `GET` | `/api/teacher/classes/assigned` | Assigned classes |
| `GET` | `/api/teacher/subjects/assigned` | Assigned subjects |

### Student (`/api/student`) — Requires `Student` role
| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/student/dashboard` | Student dashboard |
| `GET` | `/api/student/exams/upcoming` | Upcoming exams |
| `GET` | `/api/student/exams/available` | Available exams to take |
| `GET` | `/api/student/exams/{id}/details` | Exam details |
| `GET` | `/api/student/exams/{id}/take` | Get exam for taking |
| `GET` | `/api/student/exams/{id}/can-attempt` | Check if can attempt |
| `POST` | `/api/student/exams/{id}/attempt` | Start exam attempt |
| `GET` | `/api/student/exams/{id}/attempted` | Check if already attempted |
| `POST` | `/api/student/exams/submit` | Submit exam answers |
| `GET` | `/api/student/results/my` | All personal results |
| `GET` | `/api/student/results/{id}` | Single result details |
| `GET` | `/api/student/results/subject/{id}` | Results by subject |
| `GET` | `/api/student/results/marksheet` | Full marksheet summary |

---

## 🚀 Getting Started

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or SQL Server Express)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)

### Database Setup

**Option A – Using EF Core Migrations (Recommended)**

1. Update the connection string in `JWT.API/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=YOUR_SERVER;Database=StudentExamDB;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```

2. Apply the migration from the solution root:
   ```bash
   dotnet ef database update --project JWT.Infrastructure --startup-project JWT.API
   ```

**Option B – Using the SQL Script**

Run the provided `CreateDatabase.sql` script directly in SQL Server Management Studio (SSMS). Refer to `DATABASE_SETUP_GUIDE.md` for detailed instructions.

### Running the Application

The solution has **two runnable projects** that work together:

**1. Start the API (Backend)**
```bash
cd JWT.API
dotnet run
```
> API will run at: `https://localhost:7167`
> Swagger UI: `https://localhost:7167/swagger`

**2. Start the Web Frontend**
```bash
cd JWT.Web
dotnet run
```
> Web app will run at: `https://localhost:7xxx` (see console output)

> **💡 Tip:** In Visual Studio, right-click the Solution → **Set Startup Projects** → select **Multiple startup projects** → set both `JWT.API` and `JWT.Web` to **Start**.

### Configuration

Update `JWT.API/appsettings.json` to customize JWT settings:

```json
{
  "Jwt": {
    "Key": "YOUR_SECRET_KEY_MIN_32_CHARS",
    "Issuer": "StudentExamAPI",
    "Audience": "StudentExamUsers"
  }
}
```

Update `JWT.Web/appsettings.json` to point to the correct API base URL:

```json
{
  "Api": {
    "BaseUrl": "https://localhost:7167"
  }
}
```

---

## 👥 User Roles & Permissions

| Feature | Admin | Teacher | Student |
|---|:---:|:---:|:---:|
| Manage Users | ✅ | ❌ | ❌ |
| Manage Subjects & Classes | ✅ | ❌ | ❌ |
| Assign Teachers to Subjects | ✅ | ❌ | ❌ |
| Enroll Students | ✅ | ❌ | ❌ |
| Create Questions | ❌ | ✅ | ❌ |
| Create Exams | ✅ | ✅ | ❌ |
| Publish / Unpublish Exams | ✅ | ✅ (own) | ❌ |
| Take Exams | ❌ | ❌ | ✅ |
| View Own Results | ❌ | ❌ | ✅ |
| View Class Results | ❌ | ✅ | ❌ |
| Update Student Marks | ❌ | ✅ | ❌ |
| View All Exams | ✅ | ✅ | ✅ |
| Admin Dashboard | ✅ | ❌ | ❌ |

---

## 🔒 Security Notes

> [!WARNING]
> Before deploying to production, make the following changes:

- **Change the JWT Secret Key** in `appsettings.json` to a strong, randomly-generated key (minimum 32 characters). Do **not** commit secrets to version control.
- **Remove the hardcoded connection string** and use environment variables or a secrets manager (e.g., `dotnet user-secrets`, Azure Key Vault).
- **Enable HTTPS** and configure proper SSL certificates.
- Consider adding **refresh token** support for improved security.

---

## 🤝 Contributing

Contributions are welcome! Please follow these steps:

1. **Fork** the repository
2. **Create a feature branch** (`git checkout -b feature/AmazingFeature`)
3. **Commit your changes** (`git commit -m 'Add some AmazingFeature'`)
4. **Push to the branch** (`git push origin feature/AmazingFeature`)
5. **Open a Pull Request**

---

## 📄 License

This project is open-source and available under the [MIT License](LICENSE).

---

<p align="center">Built with ❤️ using ASP.NET Core 9 · Clean Architecture · JWT Authentication</p>
