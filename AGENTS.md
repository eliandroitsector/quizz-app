# QuizMaster

## Project Overview

QuizMaster is a Blazor Web App for creating and playing quizzes with a leaderboard system.

**Stack**: .NET 10, Blazor Server, EF Core + SQLite

## Project Structure

| Project | Path | Purpose |
|---|---|---|
| QuizMaster.Web | `src/QuizMaster.Web/` | Blazor Web App (UI) |
| QuizMaster.Core | `src/QuizMaster.Core/` | Services + EF Core |
| QuizMaster.UnitTests | `tests/QuizMaster.UnitTests/` | xUnit unit tests |
| QuizMaster.E2ETests | `tests/QuizMaster.E2ETests/` | Playwright E2E tests |

## Entity Model

- **Quiz**: Id, Title, Description, Category, IsPublished, CreatedAt, Questions[], Scores[]
- **Question**: Id, Text, Type (MultipleChoice/TrueFalse), Points, Order, QuizId
- **Answer**: Id, Text, IsCorrect, Order, QuestionId
- **PlayerScore**: Id, PlayerName, Score, TimeTaken (sec), CompletedAt, QuizId

## Commands

```bash
# Build
dotnet build

# Run
dotnet run --project src/QuizMaster.Web

# Test
dotnet test

# Unit tests only
dotnet test tests/QuizMaster.UnitTests/

# EF Core migrations
dotnet ef migrations add <Name> --project src/QuizMaster.Core --startup-project src/QuizMaster.Web
```
