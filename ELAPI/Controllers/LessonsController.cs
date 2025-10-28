using ELAPI.DTOs;
using ELAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ELAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LessonsController : ControllerBase
{
    private readonly IMongoCollection<Lesson> _lessonsCollection;

    public LessonsController(IMongoDatabase database)
    {
        _lessonsCollection = database.GetCollection<Lesson>("lessons");
    }

    // Lấy tất cả bài học
    [HttpGet]
    public async Task<ActionResult<List<Lesson>>> GetAll()
    {
        return await _lessonsCollection.Find(_ => true).ToListAsync();
    }

    // Lấy một bài học theo ID
    [HttpGet("{id}")]
    public async Task<ActionResult<Lesson>> GetById(string id)
    {
        var lesson = await _lessonsCollection.Find(l => l.Id == id).FirstOrDefaultAsync();
        if (lesson == null)
        {
            return NotFound("Không tìm thấy bài học.");
        }
        return Ok(lesson);
    }

    // Tạo một bài học mới (yêu cầu quyền Admin)
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] LessonDto lessonDto)
    {
        var newLesson = new Lesson
        {
            Title = lessonDto.Title,
            Content = lessonDto.Content,
            SkillType = lessonDto.SkillType,
            TestId = lessonDto.TestId,
            AudioFileId = lessonDto.AudioFileId
        };
        await _lessonsCollection.InsertOneAsync(newLesson);
        return CreatedAtAction(nameof(GetById), new { id = newLesson.Id }, newLesson);
    }

    // Cập nhật một bài học (yêu cầu quyền Admin)
[HttpPut("{id}")]
[Authorize(Roles = "Admin")]
public async Task<IActionResult> Update(string id, [FromBody] Lesson updatedLesson)
{
    var existing = await _lessonsCollection.Find(l => l.Id == id).FirstOrDefaultAsync();
    if (existing == null)
        return NotFound();

    // Giữ nguyên AudioFileId nếu client không gửi
    if (string.IsNullOrEmpty(updatedLesson.AudioFileId))
        updatedLesson.AudioFileId = existing.AudioFileId;

    updatedLesson.Id = id; // Giữ lại ID cũ
    updatedLesson.CreatedAt = existing.CreatedAt;

    var result = await _lessonsCollection.ReplaceOneAsync(l => l.Id == id, updatedLesson);
    return NoContent();
}


    // Xóa một bài học (yêu cầu quyền Admin)
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(string id)
    {
        var result = await _lessonsCollection.DeleteOneAsync(l => l.Id == id);
        if (result.DeletedCount == 0)
        {
            return NotFound();
        }
        return NoContent();
    }
}
