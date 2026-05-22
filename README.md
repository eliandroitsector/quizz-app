# 🧠 QuizMaster

[![CI](https://github.com/eliandroitsector/quizz-app/actions/workflows/ci.yml/badge.svg)](https://github.com/eliandroitsector/quizz-app/actions/workflows/ci.yml)

A Blazor Web App for creating, playing, and scoring quizzes with leaderboards.

## Architecture

| Project | Path | Purpose |
|---|---|---|
| QuizMaster.Web | `src/QuizMaster.Web/` | Blazor Web App (UI) |
| QuizMaster.Core | `src/QuizMaster.Core/` | Services + EF Core |
| QuizMaster.UnitTests | `tests/QuizMaster.UnitTests/` | xUnit unit tests |
| QuizMaster.E2ETests | `tests/QuizMaster.E2ETests/` | Playwright E2E tests |

## Quick Start

```bash
# Prerequisites: .NET 10 SDK

# Build
dotnet build

# Run the app
dotnet run --project src/QuizMaster.Web

# Run tests
dotnet test
```

The app will be available at `http://localhost:5000` (or configured port).

## Features

- 📝 Create and edit quizzes with multiple question types
- 🎮 Play quizzes one question at a time
- 🏆 Leaderboard with top 10 scores
- 🔍 Filter quizzes by category
- 🌙 Dark theme UI

## Tech Stack

- .NET 10
- Blazor Web App (Server interactivity)
- Entity Framework Core + SQLite
- xUnit for testing

---

> Scaffolded by [plan-dotnet-app](https://github.com/rquintino/skills) v1.3.0