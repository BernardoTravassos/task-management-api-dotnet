# 🚀 Task Management API

Production-ready RESTful API built with .NET 9, designed to demonstrate enterprise-level backend engineering practices.

This project showcases Clean Architecture, JWT authentication, scalable design, and modern DevOps practices using Docker.
---

## ⚡ Key Highlights

- Clean Architecture (Domain-driven, layered design)
- JWT Authentication with secure password hashing (BCrypt)
- Scalable RESTful API design
- Dockerized environment (one-command startup)
- Structured logging with Serilog
- Production-grade error handling (RFC 7807)

## ✨ Features

| Category | Details |
|---|---|
| **Authentication** | JWT Bearer tokens, BCrypt password hashing, registration & login |
| **Task CRUD** | Create, read, update, delete tasks with full validation |
| **Pagination** | Server-side pagination with metadata (`totalPages`, `hasNextPage`, etc.) |
| **Filtering** | Filter tasks by status (`Pending`, `InProgress`, `Completed`, `Cancelled`) |
| **Validation** | FluentValidation with detailed error messages per field |
| **Error Handling** | RFC 7807 Problem Details responses via global middleware |
| **API Docs** | Swagger / OpenAPI with JWT support built in |
| **Logging** | Structured logging via Serilog with request timing |
| **Health Checks** | `/health` endpoint with DB connectivity check |
| **Docker** | One-command startup with `docker compose up --build` |

---

## 🏗️ Architecture

This project follows **Clean Architecture** (also known as Onion Architecture), ensuring a strict dependency rule: **inner layers never depend on outer layers**.

```
┌────────────────────────────────────────────────────────┐
│                      API Layer                         │
│   Controllers · Middleware · Swagger · DI wiring       │
├────────────────────────────────────────────────────────┤
│                 Infrastructure Layer                   │
│   EF Core · Repositories · JWT · BCrypt · Migrations  │
├────────────────────────────────────────────────────────┤
│                  Application Layer                     │
│   Services · DTOs · Validators · Interfaces            │
├────────────────────────────────────────────────────────┤
│                    Domain Layer                        │
│   Entities · Enums · Domain Exceptions · Interfaces   │
└────────────────────────────────────────────────────────┘
           ↑ Dependencies flow inward only ↑
```

### Layer Responsibilities

**Domain** — The core of the application. Contains pure business logic with no external dependencies. Entities use factory methods and enforce invariants (e.g. you cannot set a past due date, you cannot reopen a cancelled task).

**Application** — Orchestrates use cases. Depends only on Domain. Defines interfaces that Infrastructure implements (Dependency Inversion). Contains service classes, DTOs, validators, and mapping helpers.

**Infrastructure** — Implements Application interfaces. Houses EF Core `DbContext`, repositories, JWT token generation, BCrypt password hashing, and the Unit of Work pattern.

**API** — The entry point. Wires up DI, configures middleware, hosts controllers, and exposes Swagger documentation.

---

## 🛠️ Tech Stack

| Component | Technology |
|---|---|
| Runtime | .NET 9 |
| Web Framework | ASP.NET Core 9 |
| ORM | Entity Framework Core 9 |
| Database | PostgreSQL 16 |
| Authentication | JWT Bearer (Microsoft.AspNetCore.Authentication.JwtBearer) |
| Password Hashing | BCrypt.Net-Next (work factor 12) |
| Validation | FluentValidation 11 |
| Logging | Serilog + Serilog.AspNetCore |
| API Documentation | Swashbuckle / Swagger UI |
| Containerization | Docker + Docker Compose |

---

## 📁 Project Structure

```
TaskManagementAPI/
├── src/
│   ├── TaskManagement.Domain/
│   │   ├── Common/
│   │   │   └── BaseEntity.cs              # BaseEntity, BaseAuditableEntity
│   │   ├── Entities/
│   │   │   ├── User.cs                    # User aggregate root
│   │   │   └── TaskItem.cs                # Task aggregate root
│   │   ├── Enums/
│   │   │   └── TaskEnums.cs               # TaskItemStatus, TaskItemPriority
│   │   ├── Exceptions/
│   │   │   └── DomainExceptions.cs        # DomainException, NotFoundException, etc.
│   │   └── Interfaces/
│   │       └── IRepositories.cs           # IUserRepository, ITaskRepository, IUnitOfWork
│   │
│   ├── TaskManagement.Application/
│   │   ├── Common/
│   │   │   ├── Behaviors/
│   │   │   │   └── Validators.cs          # FluentValidation validators for all requests
│   │   │   ├── Interfaces/
│   │   │   │   └── IServices.cs           # IPasswordHasher, IJwtTokenGenerator, ICurrentUserService
│   │   │   └── Mappings/
│   │   │       └── MappingExtensions.cs   # Entity → DTO mapping extensions
│   │   ├── DTOs/
│   │   │   └── Dtos.cs                    # All request/response DTOs
│   │   ├── Features/
│   │   │   ├── Auth/
│   │   │   │   └── AuthService.cs         # Register, Login
│   │   │   └── Tasks/
│   │   │       └── TaskService.cs         # CRUD + pagination
│   │   └── DependencyInjection.cs
│   │
│   ├── TaskManagement.Infrastructure/
│   │   ├── Persistence/
│   │   │   ├── Context/
│   │   │   │   └── ApplicationDbContext.cs
│   │   │   ├── Configurations/
│   │   │   │   └── EntityConfigurations.cs   # EF Fluent API configs
│   │   │   └── Repositories/
│   │   │       └── Repositories.cs           # UserRepository, TaskRepository, UnitOfWork
│   │   ├── Services/
│   │   │   ├── JwtTokenGenerator.cs
│   │   │   ├── PasswordHasher.cs
│   │   │   └── CurrentUserService.cs
│   │   ├── Settings/
│   │   │   └── JwtSettings.cs
│   │   └── DependencyInjection.cs
│   │
│   └── TaskManagement.API/
│       ├── Controllers/
│       │   ├── AuthController.cs
│       │   └── TasksController.cs
│       ├── Extensions/
│       │   └── SwaggerExtensions.cs
│       ├── Middleware/
│       │   └── ExceptionHandlingMiddleware.cs
│       ├── appsettings.json
│       ├── appsettings.Development.json
│       └── Program.cs
│
├── scripts/
│   └── add-migration.sh
├── Dockerfile
├── docker-compose.yml
├── .gitignore
├── .dockerignore
└── README.md
```

---

## 🚀 Running the Project

### Option 1 — Docker (Recommended)

**Requirements:** Docker Desktop (or Docker Engine + Compose plugin)

```bash
# Clone the repository
git clone https://github.com/BernardoTravassos/task-management-api-dotnet.git
cd task-management-api

# Start everything (API + PostgreSQL)
docker compose up --build
```

The API will be available at:
- **API base URL:** `http://localhost:5000`
- **Swagger UI:** `http://localhost:5000/swagger`
- **Health check:** `http://localhost:5000/health`

> **Note:** The API automatically applies EF Core migrations on startup, so no manual database setup is needed.

To stop and remove containers:
```bash
docker compose down           # keep data volume
docker compose down -v        # also remove the database volume
```

---

### Option 2 — Local Development

**Requirements:** .NET 9 SDK, PostgreSQL 16, EF Core CLI tools

**1. Install EF Core tools:**
```bash
dotnet tool install --global dotnet-ef
```

**2. Configure the connection string** in `src/TaskManagement.API/appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=taskmanagement_db;Username=postgres;Password=yourpassword"
  }
}
```

**3. Run the migration script:**
```bash
chmod +x scripts/add-migration.sh
./scripts/add-migration.sh
```

Or manually:
```bash
dotnet ef migrations add InitialCreate \
  --project src/TaskManagement.Infrastructure \
  --startup-project src/TaskManagement.API \
  --output-dir Migrations

dotnet ef database update \
  --project src/TaskManagement.Infrastructure \
  --startup-project src/TaskManagement.API
```

**4. Run the API:**
```bash
dotnet run --project src/TaskManagement.API
```

---

## 📡 API Endpoints

### Authentication

| Method | Endpoint | Auth Required | Description |
|--------|----------|:---:|---|
| `POST` | `/api/v1/auth/register` | ❌ | Register a new user |
| `POST` | `/api/v1/auth/login` | ❌ | Login and receive JWT token |

### Tasks

| Method | Endpoint | Auth Required | Description |
|--------|----------|:---:|---|
| `GET` | `/api/v1/tasks` | ✅ | Get paginated tasks (with optional status filter) |
| `GET` | `/api/v1/tasks/{id}` | ✅ | Get a specific task by ID |
| `POST` | `/api/v1/tasks` | ✅ | Create a new task |
| `PUT` | `/api/v1/tasks/{id}` | ✅ | Update a task (title, description, priority, status, due date) |
| `DELETE` | `/api/v1/tasks/{id}` | ✅ | Delete a task permanently |

### Other

| Method | Endpoint | Description |
|--------|----------|---|
| `GET` | `/health` | Application health check |
| `GET` | `/swagger` | Swagger UI |

---

## 📝 Example Requests

### Register

```bash
curl -X POST http://localhost:5000/api/v1/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Jane",
    "lastName": "Doe",
    "email": "jane.doe@example.com",
    "password": "Secure@Pass1"
  }'
```

**Response `201 Created`:**
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "tokenType": "Bearer",
  "expiresAt": "2025-05-01T12:00:00Z",
  "user": {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "firstName": "Jane",
    "lastName": "Doe",
    "email": "jane.doe@example.com",
    "fullName": "Jane Doe"
  }
}
```

---

### Login

```bash
curl -X POST http://localhost:5000/api/v1/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "jane.doe@example.com",
    "password": "Secure@Pass1"
  }'
```

---

### Create a Task

```bash
TOKEN="your-jwt-token-here"

curl -X POST http://localhost:5000/api/v1/tasks \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "title": "Refactor authentication module",
    "description": "Extract JWT logic into a dedicated service class",
    "priority": 2,
    "dueDate": "2025-06-01T00:00:00Z"
  }'
```

**Priority values:** `0` = Low, `1` = Medium, `2` = High, `3` = Critical

---

### Get Tasks (with pagination and filter)

```bash
# All tasks, page 1
curl http://localhost:5000/api/v1/tasks \
  -H "Authorization: Bearer $TOKEN"

# Pending tasks, page 2, 5 per page
curl "http://localhost:5000/api/v1/tasks?status=0&pageNumber=2&pageSize=5" \
  -H "Authorization: Bearer $TOKEN"
```

**Response:**
```json
{
  "items": [
    {
      "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "title": "Refactor authentication module",
      "description": "Extract JWT logic into a dedicated service class",
      "status": 0,
      "statusDisplay": "Pending",
      "priority": 2,
      "priorityDisplay": "High",
      "dueDate": "2025-06-01T00:00:00Z",
      "isOverdue": false,
      "createdAt": "2025-04-30T10:00:00Z",
      "updatedAt": null
    }
  ],
  "totalCount": 1,
  "pageNumber": 1,
  "pageSize": 10,
  "totalPages": 1,
  "hasPreviousPage": false,
  "hasNextPage": false
}
```

---

### Update a Task

```bash
curl -X PUT http://localhost:5000/api/v1/tasks/{task-id} \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "title": "Refactor authentication module",
    "description": "Done — JWT service extracted and tested",
    "priority": 2,
    "status": 2,
    "dueDate": null
  }'
```

**Status values:** `0` = Pending, `1` = InProgress, `2` = Completed, `3` = Cancelled

---

### Delete a Task

```bash
curl -X DELETE http://localhost:5000/api/v1/tasks/{task-id} \
  -H "Authorization: Bearer $TOKEN"
```

**Response:** `204 No Content`

---

## ❗ Error Responses

All errors follow [RFC 7807 Problem Details](https://tools.ietf.org/html/rfc7807):

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Validation Failed",
  "status": 400,
  "detail": "One or more validation errors occurred.",
  "traceId": "00-abc123-def456-00",
  "errors": {
    "Password": [
      "Password must be at least 8 characters.",
      "Password must contain at least one uppercase letter."
    ]
  }
}
```

---

## 🔐 Security Notes

- Passwords are hashed using **BCrypt** with work factor 12 (not MD5/SHA).
- JWT tokens expire after **24 hours** by default (configurable).
- The `ClockSkew` is set to `TimeSpan.Zero` — no grace period on expired tokens.
- All task endpoints are scoped to the authenticated user — users cannot access or modify other users' tasks.
- The API runs as a **non-root user** inside the Docker container.

---

## ⚙️ Configuration Reference

| Key | Default | Description |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | (local postgres) | PostgreSQL connection string |
| `JwtSettings:SecretKey` | (change this!) | HMAC-SHA256 signing key (min 32 chars) |
| `JwtSettings:Issuer` | `TaskManagementAPI` | JWT issuer claim |
| `JwtSettings:Audience` | `TaskManagementClients` | JWT audience claim |
| `JwtSettings:ExpirationInMinutes` | `1440` | Token lifetime in minutes (24h default) |

---

## 📜 License

This project is licensed under the [MIT License](https://opensource.org/licenses/MIT).
