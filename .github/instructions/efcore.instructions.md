---
applyTo: "**/Data/**,**/Entities/**"
---

# EF Core Instructions

- Use SQLite as the database provider
- All entities use int Id as primary key
- Use HasData() in OnModelCreating for seed data
- Use async methods for all database operations
- Include navigation properties with eager loading (.Include()) when needed
- Run migrations with: `dotnet ef migrations add <Name> --project src/QuizMaster.Core --startup-project src/QuizMaster.Web`
