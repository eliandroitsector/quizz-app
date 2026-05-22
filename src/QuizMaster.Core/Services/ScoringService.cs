using Microsoft.EntityFrameworkCore;
using QuizMaster.Core.Data;
using QuizMaster.Core.Entities;

namespace QuizMaster.Core.Services;

public class ScoringService : IScoringService
{
    private readonly AppDbContext _db;

    public ScoringService(AppDbContext db) => _db = db;

    public async Task<PlayerScore> SubmitAnswersAsync(int quizId, string playerName, Dictionary<int, int> answers, int timeTaken)
    {
        var questions = await _db.Questions
            .Include(q => q.Answers)
            .Where(q => q.QuizId == quizId)
            .ToListAsync();

        var correctAnswerIds = questions.ToDictionary(
            q => q.Id,
            q => q.Answers.First(a => a.IsCorrect).Id
        );

        var score = CalculateScore(answers, correctAnswerIds);
        var earnedPoints = 0;
        foreach (var question in questions)
        {
            if (answers.TryGetValue(question.Id, out var answerId))
            {
                var correctAnswer = question.Answers.First(a => a.IsCorrect);
                if (answerId == correctAnswer.Id)
                {
                    earnedPoints += question.Points;
                }
            }
        }

        var playerScore = new PlayerScore
        {
            PlayerName = playerName,
            Score = earnedPoints,
            TimeTaken = timeTaken,
            CompletedAt = DateTime.UtcNow,
            QuizId = quizId
        };

        _db.PlayerScores.Add(playerScore);
        await _db.SaveChangesAsync();
        return playerScore;
    }

    public int CalculateScore(Dictionary<int, int> answers, Dictionary<int, int> correctAnswerIds)
    {
        var score = 0;
        foreach (var (questionId, answerId) in answers)
        {
            if (correctAnswerIds.TryGetValue(questionId, out var correctId) && answerId == correctId)
            {
                score++;
            }
        }

        return score;
    }
}
