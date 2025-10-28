using System.Security.Claims;
using ELAPI.Dtos;
using ELAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace ELAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ResultsController : ControllerBase
{
    private readonly IMongoCollection<UserResult> _resultsCollection;
    private readonly IMongoCollection<Test> _testsCollection;

    public ResultsController(IMongoDatabase database)
    {
        _resultsCollection = database.GetCollection<UserResult>("results");
        _testsCollection = database.GetCollection<Test>("tests");
    }

    [HttpPost("submit")]
    public async Task<IActionResult> SubmitTest([FromBody] SubmitTestDto submissionDto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }

        var test = await _testsCollection.Find(t => t.Id == submissionDto.TestId).FirstOrDefaultAsync();
        if (test == null)
        {
            return NotFound("Bài test không tồn tại.");
        }

        // Logic chấm điểm
        double correctAnswers = 0;
        foreach (var userAnswer in submissionDto.Answers)
        {
            var question = test.Questions.FirstOrDefault(q => q.Id == userAnswer.QuestionId);
            if (question != null && question.CorrectAnswer.Equals(userAnswer.SelectedAnswer, StringComparison.OrdinalIgnoreCase))
            {
                correctAnswers++;
            }
        }

        var score = (correctAnswers / test.Questions.Count) * 100;

        var result = new UserResult
        {
            UserId = userId,
            TestId = submissionDto.TestId,
            Answers = submissionDto.Answers,
            Score = Math.Round(score, 2),
            TakenAt = DateTime.UtcNow
        };

        await _resultsCollection.InsertOneAsync(result);

        return Ok(result);
    }

    [HttpGet("my-results")]
    public async Task<ActionResult<List<UserResult>>> GetMyResults()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var results = await _resultsCollection.Find(r => r.UserId == userId).ToListAsync();
        return Ok(results);
    }
    
    [HttpGet("user/{userId}")]
    [Authorize(Roles="Admin")] // Admin xem kết quả của người dùng khác [cite: 11]
    public async Task<ActionResult<List<UserResult>>> GetResultsForUser(string userId)
    {
         var results = await _resultsCollection.Find(r => r.UserId == userId).ToListAsync();
        return Ok(results);
    }
}