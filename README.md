# Goal Planner

A full-stack goal tracking application that helps you create, manage, and track progress toward your goals.

## Tech Stack

| Layer | Technology |
|-------|------------|
| **Backend** | ASP.NET Core 9 Minimal API |
| **Frontend** | React 19 + Vite 7 + TypeScript |
| **Testing** | xUnit |
| **Architecture** | Service layer with EF Core + SQLite |

## Features

- **Create Goal** – Add new goals with title, target date, and progress percentage
- **View Goals** – List all goals with progress tracking
- **Update Goal** – Edit existing goal details
- **Delete Goal** – Remove goals with confirmation
- **Progress Tracking** – Track completion percentage (0–100%)
- **Input Validation** – Server-side validation for dates and progress
- **JWT Authentication** – Secure API with token-based auth; register and login
- **Multi-user Isolation** – Goals are scoped per authenticated user

## Project Structure

```
goalplanner/
├── GoalPlannerApi/                 # ASP.NET Core Web API
│   ├── Data/
│   │   └── AppDbContext.cs
│   ├── Endpoints/
│   │   ├── AuthEndpoints.cs
│   │   └── GoalEndpoints.cs
│   ├── Models/
│   │   ├── CreateGoalRequest.cs
│   │   ├── Goal.cs
│   │   ├── UpdateGoalRequest.cs
│   │   └── User.cs
│   ├── Services/
│   │   ├── AuthService.cs
│   │   ├── GoalService.cs
│   │   ├── IAuthService.cs
│   │   └── IGoalService.cs
│   └── Program.cs
├── GoalPlannerApi.Tests/           # xUnit unit tests
│   └── Services/
│       └── GoalServiceTests.cs
├── goalplanner-frontend/           # React + Vite app
│   ├── src/
│   │   ├── App.tsx
│   │   ├── main.tsx
│   │   └── index.css
│   └── package.json
└── GoalPlanner.sln
```

## How to Run Backend

```bash
cd GoalPlannerApi
dotnet run
```

The API runs at **http://localhost:5197**. Swagger UI is available at `/swagger` in Development.

## How to Run Frontend

```bash
cd goalplanner-frontend
npm install
npm run dev
```

The app runs at **http://localhost:5173**.

## API Base URL

- **Development:** `http://localhost:5197/api`

### Endpoints

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/api/auth/register` | No | Register a new user |
| POST | `/api/auth/login` | No | Login and get JWT |
| GET | `/api/goals` | Yes | Get all goals (filtered by user) |
| GET | `/api/goals/{id}` | Yes | Get goal by ID |
| POST | `/api/goals` | Yes | Create a goal |
| PUT | `/api/goals/{id}` | Yes | Update a goal |
| DELETE | `/api/goals/{id}` | Yes | Delete a goal |

All goal endpoints require a valid JWT in the `Authorization: Bearer {token}` header.

CORS is configured to allow requests from `http://localhost:5173`.

## Database Setup (EF Core Migrations)

From the solution root, run:

```bash
cd GoalPlannerApi
dotnet ef migrations add InitialCreate
dotnet ef database update
```

This creates `goalplanner.db` in the GoalPlannerApi directory. Ensure no API instance is running during migration.

## Running Tests

```bash
cd GoalPlannerApi.Tests
dotnet test
```

## Future Improvements

- **Docker** – Containerize backend and frontend for easy deployment

---

*Built for portfolio demonstration.*
