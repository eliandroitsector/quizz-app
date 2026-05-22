using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using QuizMaster.Core.Data;
using QuizMaster.Core.Entities;
using QuizMaster.Core.Services;

namespace QuizMaster.UnitTests;

public class ScoringServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _db;
    private readonly ScoringService _service;

    public ScoringServiceTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;
        _db = new AppDbContext(options);
        _db.Database.EnsureCreated();
        _service = new ScoringService(_db);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task SubmitAnswersAsync_CorrectAnswersOnly_MaxScore()
    {
        // Quiz 1 has questions 1,2,3 with correct answers 2,5,7 (each 10pts)
        var answers = new Dictionary<int, int> { { 1, 2 }, { 2, 5 }, { 3, 7 } };
        var result = await _service.SubmitAnswersAsync(1, "TestPlayer", answers, 30);
        Assert.Equal(30, result.Score);
    }

    [Fact]
    public async Task SubmitAnswersAsync_PartialCorrect_PartialScore()
    {
        // Only answer Q1 correctly (answer 2 = Paris)
        var answers = new Dictionary<int, int> { { 1, 2 }, { 2, 4 }, { 3, 6 } };
        var result = await _service.SubmitAnswersAsync(1, "Partial", answers, 45);
        Assert.Equal(10, result.Score);
    }

    [Fact]
    public async Task SubmitAnswersAsync_AllWrong_ZeroScore()
    {
        var answers = new Dictionary<int, int> { { 1, 1 }, { 2, 4 }, { 3, 6 } };
        var result = await _service.SubmitAnswersAsync(1, "Wrong", answers, 60);
        Assert.Equal(0, result.Score);
    }

    [Fact]
    public async Task SubmitAnswersAsync_PersistsPlayerScore()
    {
        var answers = new Dictionary<int, int> { { 1, 2 } };
        var result = await _service.SubmitAnswersAsync(1, "Persisted", answers, 20);
        
        var saved = await _db.PlayerScores.FirstOrDefaultAsync(s => s.PlayerName == "Persisted");
        Assert.NotNull(saved);
        Assert.Equal(result.Score, saved.Score);
    }

    [Fact]
    public void CalculateScore_CountsCorrectAnswers()
    {
        var answers = new Dictionary<int, int> { { 1, 10 }, { 2, 20 }, { 3, 30 } };
        var correct = new Dictionary<int, int> { { 1, 10 }, { 2, 99 }, { 3, 30 } };
        var score = _service.CalculateScore(answers, correct);
        Assert.Equal(2, score);
    }
}
