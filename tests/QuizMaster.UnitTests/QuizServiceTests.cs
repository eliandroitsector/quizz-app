using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using QuizMaster.Core.Data;
using QuizMaster.Core.Entities;
using QuizMaster.Core.Services;

namespace QuizMaster.UnitTests;

public class QuizServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _db;
    private readonly QuizService _service;

    public QuizServiceTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;
        _db = new AppDbContext(options);
        _db.Database.EnsureCreated();
        _service = new QuizService(_db);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task GetPublishedQuizzesAsync_ReturnsOnlyPublished()
    {
        // Seed data has 3 published quizzes
        var result = await _service.GetPublishedQuizzesAsync();
        Assert.True(result.Count >= 3);
        Assert.All(result, q => Assert.True(q.IsPublished));
    }

    [Fact]
    public async Task GetQuizByIdAsync_IncludesQuestionsAndAnswers()
    {
        var result = await _service.GetQuizByIdAsync(1);
        Assert.NotNull(result);
        Assert.NotEmpty(result.Questions);
        Assert.All(result.Questions, q => Assert.NotEmpty(q.Answers));
    }

    [Fact]
    public async Task CreateQuizAsync_PersistsAndReturnsId()
    {
        var quiz = new Quiz
        {
            Title = "New Quiz",
            Description = "Test",
            Category = "Test",
            IsPublished = true
        };
        var created = await _service.CreateQuizAsync(quiz);
        Assert.True(created.Id > 0);

        var fetched = await _service.GetQuizByIdAsync(created.Id);
        Assert.NotNull(fetched);
        Assert.Equal("New Quiz", fetched.Title);
    }

    [Fact]
    public async Task DeleteQuizAsync_RemovesQuiz()
    {
        var quiz = new Quiz { Title = "To Delete", Description = "x", Category = "x", IsPublished = false };
        _db.Quizzes.Add(quiz);
        await _db.SaveChangesAsync();

        await _service.DeleteQuizAsync(quiz.Id);
        var result = await _service.GetQuizByIdAsync(quiz.Id);
        Assert.Null(result);
    }

    [Fact]
    public async Task GetLeaderboardAsync_ReturnsOrderedByScoreDesc()
    {
        var scores = await _service.GetLeaderboardAsync(1);
        Assert.NotEmpty(scores);
        for (int i = 1; i < scores.Count; i++)
        {
            Assert.True(scores[i - 1].Score >= scores[i].Score);
        }
    }
}
