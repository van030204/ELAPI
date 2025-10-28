using ELAPI.Dtos;
using ELAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace ELAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Yêu cầu đăng nhập cho tất cả các hành động
public class TestsController : ControllerBase
{
    private readonly IMongoCollection<Test> _testsCollection;

    public TestsController(IMongoDatabase database)
    {
        _testsCollection = database.GetCollection<Test>("tests");
    }

    [HttpGet]
    public async Task<ActionResult<List<Test>>> GetAllTests()
    {
        return await _testsCollection.Find(_ => true).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Test>> GetTestById(string id)
    {
        var test = await _testsCollection.Find(t => t.Id == id).FirstOrDefaultAsync();
        if (test == null)
        {
            return NotFound("Không tìm thấy bài test.");
        }
        return Ok(test);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")] // Chỉ Admin mới có quyền tạo
    public async Task<IActionResult> CreateTest([FromBody] CreateTestDto createTestDto)
    {
        var newTest = new Test
        {
            Title = createTestDto.Title,
            Description = createTestDto.Description,
            Questions = createTestDto.Questions,
            CreatedAt = DateTime.UtcNow
        };

        await _testsCollection.InsertOneAsync(newTest);
        return CreatedAtAction(nameof(GetTestById), new { id = newTest.Id }, newTest);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")] // Chỉ Admin mới có quyền sửa
    public async Task<IActionResult> UpdateTest(string id, [FromBody] Test updatedTest)
    {
        var result = await _testsCollection.ReplaceOneAsync(t => t.Id == id, updatedTest);
        if (result.MatchedCount == 0)
        {
            return NotFound("Không tìm thấy bài test để cập nhật.");
        }
        return NoContent(); // Cập nhật thành công
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")] // Chỉ Admin mới có quyền xóa
    public async Task<IActionResult> DeleteTest(string id)
    {
        var result = await _testsCollection.DeleteOneAsync(t => t.Id == id);
        if (result.DeletedCount == 0)
        {
            return NotFound("Không tìm thấy bài test để xóa.");
        }
        return NoContent(); // Xóa thành công
    }
}