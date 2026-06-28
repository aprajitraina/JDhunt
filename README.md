# JDhunt — AI-Powered Job Application Assistant

Generate personalized recruiter emails and LinkedIn messages from job descriptions using OpenAI/Gemini, with SQLite persistence and application history.

## Tech Stack

| Layer | Technology |
|-------|------------|
| Backend | ASP.NET Core 8 Web API |
| Frontend | React 19 + Vite |
| Database | SQLite (local) / SQL Server (production) |
| AI | OpenAI Chat Completions API |
| Architecture | Clean Architecture (Domain → Application → Infrastructure → Api) |

## Project Structure

```
JDhunt/
├── src/
│   ├── Api/                 # HTTP layer, controllers, middleware
│   ├── Application/         # DTOs, interfaces, business services
│   ├── Domain/              # Entities
│   └── Infrastructure/      # EF Core, OpenAI, repositories
├── frontend/
│   └── src/
│       ├── pages/           # Generate Application page
│       ├── components/      # LoadingSpinner, ResultCard
│       └── services/        # Axios API client
├── scripts/
│   ├── sqlite/              # Manual SQLite DDL
│   └── sqlserver/           # Manual SQL Server DDL
└── JDhunt.sln
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/)
- [OpenAI API key](https://platform.openai.com/api-keys)

## Quick Start

### 1. Configure Credentials

Edit `src/Api/appsettings.Development.json`:

**Admin login** (default):
```json
"AppAuth": {
  "Username": "admin",
  "Password": "ChangeMe123"
}
```

**OpenAI API key** (optional if using Gemini):

```json
{
  "OpenAI": {
    "ApiKey": "sk-your-key-here"
  }
}
```

> Never commit real API keys. Use User Secrets in production:

```bash
cd src/Api
dotnet user-secrets init
dotnet user-secrets set "OpenAI:ApiKey" "sk-your-key-here"
```

### 2. Run the Backend

```bash
cd src/Api
dotnet run
```

- API: http://localhost:5166
- Swagger: http://localhost:5166/swagger
- SQLite database is created automatically at `src/Api/jobassistant.db`

### 3. Run Database Migrations (optional — auto-applied on startup)

```bash
dotnet ef migrations add InitialSqlite --project src/Infrastructure/JDhunt.Infrastructure.csproj --startup-project src/Api/JDhunt.Api.csproj --output-dir Data/Migrations
dotnet ef database update --project src/Infrastructure/JDhunt.Infrastructure.csproj --startup-project src/Api/JDhunt.Api.csproj
```

### 4. Run the Frontend

```bash
cd frontend
npm install
npm run dev
```

- UI: http://localhost:5173
- **Generate** — create new applications
- **Applications** — view history table
- **Dashboard** — pipeline stats by status

## Application History API

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/applications` | All applications (newest first) |
| GET | `/api/applications/{id}` | Single application details |
| GET | `/api/applications/dashboard` | Dashboard counts by status |
| PATCH | `/api/applications/{id}/status` | Update status (`Draft`, `Applied`, etc.) |
| DELETE | `/api/applications/{id}` | Remove application |

Generate endpoint (`POST /api/jobs/generate`) is unchanged.

## Authentication

Lightweight JWT auth with a single admin user from configuration (no database users).

| Endpoint | Auth |
|----------|------|
| `POST /api/auth/login` | Public |
| All other `/api/*` endpoints | Bearer JWT required |

**Login:** `POST /api/auth/login` with `{ "username": "admin", "password": "ChangeMe123" }`

Returns `{ "token": "...", "expiresAt": "...", "username": "admin" }`.

The React app stores the token in `localStorage` and sends `Authorization: Bearer <token>` on every API call.

Change `Jwt:Key` in production to a strong secret (32+ characters).

## API Endpoint

**POST** `/api/jobs/generate`

Request:

```json
{
  "recruiterEmail": "recruiter@company.com",
  "jobDescription": "Full job description text..."
}
```

Response:

```json
{
  "companyName": "Acme Corp",
  "roleName": "Senior .NET Developer",
  "skills": ["C#", "ASP.NET Core", "React"],
  "emailSubject": "...",
  "emailBody": "...",
  "linkedinMessage": "..."
}
```

## SQL Server (Production)

Update `src/Api/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=JDhunt;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Database": {
    "UseSqlite": false
  }
}
```

Apply migrations:

```bash
dotnet ef database update --project src/Infrastructure/JDhunt.Infrastructure.csproj --startup-project src/Api/JDhunt.Api.csproj
```

Or run the manual script: `scripts/sqlserver/001_InitialCreate.sql`

## Database Tables

**Jobs** — stores job description and extracted metadata  
**Applications** — stores generated email and LinkedIn content linked to a job

## Architecture Overview

```
React UI  →  JobsController  →  JobService  →  OpenAIService (analyze JD)
                              ↓
                         JobRepository  →  AppDbContext  →  SQLite/SQL Server
```

## Key Files

| File | Purpose |
|------|---------|
| `Domain/Entities/Job.cs` | Job entity |
| `Domain/Entities/JobApplication.cs` | Generated application entity |
| `Application/Services/JobService.cs` | Orchestrates AI + persistence |
| `Infrastructure/Services/OpenAIService.cs` | OpenAI Chat Completions integration |
| `Api/Controllers/JobsController.cs` | REST endpoint |
| `Api/Middleware/ExceptionHandlingMiddleware.cs` | Global error handling |
| `frontend/src/pages/GenerateApplication.jsx` | Main UI page |

## License

MIT
