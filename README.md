# Goal Planner

A full-stack goal tracking application that helps you create, manage, and track progress toward your goals.

## Tech Stack

| Layer | Technology |
|-------|------------|
| **Backend** | ASP.NET Core 9 Minimal API |
| **Frontend** | React 19 + Vite 7 + TypeScript |
| **Testing** | xUnit |
| **Architecture** | Service layer with in-memory storage |

## Features

- **Create Goal** – Add new goals with title, target date, and progress percentage
- **View Goals** – List all goals with progress tracking
- **Update Goal** – Edit existing goal details
- **Delete Goal** – Remove goals with confirmation
- **Progress Tracking** – Track completion percentage (0–100%)
- **Input Validation** – Server-side validation for dates and progress

## Project Structure

```
goalplanner/
├── GoalPlannerApi/                 # ASP.NET Core Web API
│   ├── Endpoints/
│   │   └── GoalEndpoints.cs
│   ├── Models/
│   │   ├── Goal.cs
│   │   ├── CreateGoalRequest.cs
│   │   └── UpdateGoalRequest.cs
│   ├── Services/
│   │   ├── IGoalService.cs
│   │   └── GoalService.cs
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

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/goals` | Get all goals |
| GET | `/api/goals/{id}` | Get goal by ID |
| POST | `/api/goals` | Create a goal |
| PUT | `/api/goals/{id}` | Update a goal |
| DELETE | `/api/goals/{id}` | Delete a goal |

CORS is configured to allow requests from `http://localhost:5173`.

## Running Tests

```bash
cd GoalPlannerApi.Tests
dotnet test
```

## Future Improvements

- **JWT Authentication** – Secure API with token-based auth
- **Entity Framework Core** – Persist goals to SQLite/PostgreSQL
- **Docker** – Containerize backend and frontend for easy deployment

---

*Built for portfolio demonstration.*
