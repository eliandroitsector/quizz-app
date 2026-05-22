using Microsoft.EntityFrameworkCore;
using QuizMaster.Core.Entities;

namespace QuizMaster.Core.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Answer> Answers => Set<Answer>();
    public DbSet<PlayerScore> PlayerScores => Set<PlayerScore>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Quiz>().HasData(
            new Quiz { Id = 1, Title = "General Knowledge", Description = "Test your general knowledge!", Category = "General", IsPublished = true, CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Quiz { Id = 2, Title = "History 101", Description = "How well do you know history?", Category = "History", IsPublished = true, CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc) },
            new Quiz { Id = 3, Title = "Math Challenge", Description = "Put your math skills to the test!", Category = "Math", IsPublished = true, CreatedAt = new DateTime(2025, 1, 3, 0, 0, 0, DateTimeKind.Utc) }
        );

        modelBuilder.Entity<Question>().HasData(
            new Question { Id = 1, Text = "What is the capital of France?", Type = QuestionType.MultipleChoice, Points = 10, Order = 1, QuizId = 1 },
            new Question { Id = 2, Text = "The Earth is flat.", Type = QuestionType.TrueFalse, Points = 10, Order = 2, QuizId = 1 },
            new Question { Id = 3, Text = "Which planet is known as the Red Planet?", Type = QuestionType.MultipleChoice, Points = 10, Order = 3, QuizId = 1 },
            new Question { Id = 4, Text = "In which year did World War II end?", Type = QuestionType.MultipleChoice, Points = 10, Order = 1, QuizId = 2 },
            new Question { Id = 5, Text = "The Great Wall of China is visible from space.", Type = QuestionType.TrueFalse, Points = 10, Order = 2, QuizId = 2 },
            new Question { Id = 6, Text = "Who was the first President of the United States?", Type = QuestionType.MultipleChoice, Points = 10, Order = 3, QuizId = 2 },
            new Question { Id = 7, Text = "What is 15 × 7?", Type = QuestionType.MultipleChoice, Points = 10, Order = 1, QuizId = 3 },
            new Question { Id = 8, Text = "The square root of 144 is 12.", Type = QuestionType.TrueFalse, Points = 10, Order = 2, QuizId = 3 }
        );

        modelBuilder.Entity<Answer>().HasData(
            new Answer { Id = 1, Text = "London", IsCorrect = false, Order = 1, QuestionId = 1 },
            new Answer { Id = 2, Text = "Paris", IsCorrect = true, Order = 2, QuestionId = 1 },
            new Answer { Id = 3, Text = "Berlin", IsCorrect = false, Order = 3, QuestionId = 1 },
            new Answer { Id = 4, Text = "True", IsCorrect = false, Order = 1, QuestionId = 2 },
            new Answer { Id = 5, Text = "False", IsCorrect = true, Order = 2, QuestionId = 2 },
            new Answer { Id = 6, Text = "Venus", IsCorrect = false, Order = 1, QuestionId = 3 },
            new Answer { Id = 7, Text = "Mars", IsCorrect = true, Order = 2, QuestionId = 3 },
            new Answer { Id = 8, Text = "Jupiter", IsCorrect = false, Order = 3, QuestionId = 3 },
            new Answer { Id = 9, Text = "1943", IsCorrect = false, Order = 1, QuestionId = 4 },
            new Answer { Id = 10, Text = "1945", IsCorrect = true, Order = 2, QuestionId = 4 },
            new Answer { Id = 11, Text = "1950", IsCorrect = false, Order = 3, QuestionId = 4 },
            new Answer { Id = 12, Text = "True", IsCorrect = false, Order = 1, QuestionId = 5 },
            new Answer { Id = 13, Text = "False", IsCorrect = true, Order = 2, QuestionId = 5 },
            new Answer { Id = 14, Text = "Thomas Jefferson", IsCorrect = false, Order = 1, QuestionId = 6 },
            new Answer { Id = 15, Text = "George Washington", IsCorrect = true, Order = 2, QuestionId = 6 },
            new Answer { Id = 16, Text = "Abraham Lincoln", IsCorrect = false, Order = 3, QuestionId = 6 },
            new Answer { Id = 17, Text = "95", IsCorrect = false, Order = 1, QuestionId = 7 },
            new Answer { Id = 18, Text = "105", IsCorrect = true, Order = 2, QuestionId = 7 },
            new Answer { Id = 19, Text = "115", IsCorrect = false, Order = 3, QuestionId = 7 },
            new Answer { Id = 20, Text = "True", IsCorrect = true, Order = 1, QuestionId = 8 },
            new Answer { Id = 21, Text = "False", IsCorrect = false, Order = 2, QuestionId = 8 }
        );

        modelBuilder.Entity<PlayerScore>().HasData(
            new PlayerScore { Id = 1, PlayerName = "Alice", Score = 30, TimeTaken = 45, CompletedAt = new DateTime(2025, 2, 1, 0, 0, 0, DateTimeKind.Utc), QuizId = 1 },
            new PlayerScore { Id = 2, PlayerName = "Bob", Score = 20, TimeTaken = 60, CompletedAt = new DateTime(2025, 2, 2, 0, 0, 0, DateTimeKind.Utc), QuizId = 1 },
            new PlayerScore { Id = 3, PlayerName = "Charlie", Score = 30, TimeTaken = 38, CompletedAt = new DateTime(2025, 2, 3, 0, 0, 0, DateTimeKind.Utc), QuizId = 2 },
            new PlayerScore { Id = 4, PlayerName = "Diana", Score = 10, TimeTaken = 90, CompletedAt = new DateTime(2025, 2, 4, 0, 0, 0, DateTimeKind.Utc), QuizId = 2 },
            new PlayerScore { Id = 5, PlayerName = "Eve", Score = 20, TimeTaken = 55, CompletedAt = new DateTime(2025, 2, 5, 0, 0, 0, DateTimeKind.Utc), QuizId = 3 }
        );
    }
}
