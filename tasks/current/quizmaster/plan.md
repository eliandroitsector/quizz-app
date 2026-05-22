# QuizMaster — Build Plan

> Stack: .NET 10 · Blazor Web App · Blazor Blueprint · EF Core + SQLite · Playwright · GitHub Actions

---

## Solution Overview

| Project | Path | Purpose |
|---|---|---|
| QuizMaster.Web | `src/QuizMaster.Web/` | Blazor Web App (UI) |
| QuizMaster.Core | `src/QuizMaster.Core/` | Services + EF Core |
| QuizMaster.UnitTests | `tests/QuizMaster.UnitTests/` | xUnit |
| QuizMaster.E2ETests | `tests/QuizMaster.E2ETests/` | Playwright + WebAppFactory |

## Entity Model

- **Quiz**: Id, Title, Description, Category, IsPublished, CreatedAt, Questions[], Scores[]
- **Question**: Id, Text, Type (MultipleChoice/TrueFalse), Points, Order, QuizId
- **Answer**: Id, Text, IsCorrect, Order, QuestionId
- **PlayerScore**: Id, PlayerName, Score, TimeTaken (sec), CompletedAt, QuizId

## Page Inventory

| Route | Mode | Purpose |
|---|---|---|
| `/` | Static | Quiz list (published), search by category |
| `/quiz/{id}` | Static | Quiz detail + "Start" button |
| `/quiz/edit/{id?}` | InteractiveServer | Create/edit quiz + questions |
| `/quiz/play/{id}` | InteractiveServer | 1 question at a time, submit answers |
| `/quiz/{id}/leaderboard` | Static | Top 10 scores ranked |
