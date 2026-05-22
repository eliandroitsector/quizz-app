using Microsoft.EntityFrameworkCore;
using QuizMaster.Core.Data;
using QuizMaster.Core.Entities;

namespace QuizMaster.Core.Services;

public class QuizService : IQuizService
{
    private readonly AppDbContext _db;

    public QuizService(AppDbContext db) => _db = db;

    public async Task<List<Quiz>> GetPublishedQuizzesAsync()
        => await _db.Quizzes.Where(q => q.IsPublished).ToListAsync();

    public async Task<Quiz?> GetQuizByIdAsync(int id)
        => await _db.Quizzes
            .Include(q => q.Questions).ThenInclude(q => q.Answers)
            .Include(q => q.Scores)
            .FirstOrDefaultAsync(q => q.Id == id);

    public async Task<Quiz> CreateQuizAsync(Quiz quiz)
    {
        _db.Quizzes.Add(quiz);
        await _db.SaveChangesAsync();
        return quiz;
    }

    public async Task UpdateQuizAsync(Quiz quiz)
    {
        _db.Quizzes.Update(quiz);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteQuizAsync(int id)
    {
        var quiz = await _db.Quizzes.FindAsync(id);
        if (quiz != null)
        {
            _db.Quizzes.Remove(quiz);
            await _db.SaveChangesAsync();
        }
    }

    public async Task<List<Question>> GetQuestionsByQuizIdAsync(int quizId)
        => await _db.Questions
            .Include(q => q.Answers)
            .Where(q => q.QuizId == quizId)
            .OrderBy(q => q.Order)
            .ToListAsync();

    public async Task<List<PlayerScore>> GetLeaderboardAsync(int quizId, int limit = 10)
        => await _db.PlayerScores
            .Where(s => s.QuizId == quizId)
            .OrderByDescending(s => s.Score)
            .ThenBy(s => s.TimeTaken)
            .Take(limit)
            .ToListAsync();
}
