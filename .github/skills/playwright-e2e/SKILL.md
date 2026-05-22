# Playwright E2E Skill

## Overview
E2E testing patterns for QuizMaster using Playwright with WebApplicationFactory.

## Setup
- Tests are in `tests/QuizMaster.E2ETests/`
- Uses `Microsoft.Playwright` and `Microsoft.AspNetCore.Mvc.Testing` NuGet packages
- App is hosted using WebApplicationFactory for isolated testing

## Patterns
- Start the app with WebApplicationFactory
- Navigate to pages and assert content
- Use `Page.GetByRole()`, `Page.GetByText()` for resilient selectors
- Take screenshots for visual verification
