using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ELAPI.Models;

public class Test
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; } // Tương đương TestId [cite: 47]

    [BsonElement("title")]
    public string Title { get; set; } = string.Empty; // Tiêu đề bài kiểm tra [cite: 48]

    [BsonElement("description")]
    public string Description { get; set; } = string.Empty; // Mô tả ngắn [cite: 49]

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // Ngày tạo [cite: 50]

    [BsonElement("questions")]
    public List<Question> Questions { get; set; } = new List<Question>(); // Một bài test có nhiều câu hỏi 
}

public class Question
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; } // Tương đương QuestionId [cite: 53]

    [BsonElement("questionText")]
    public string QuestionText { get; set; } = string.Empty; // Nội dung câu hỏi [cite: 55]

    // Thay vì dùng JSON string, ta dùng một danh sách các chuỗi cho các lựa chọn [cite: 56]
    [BsonElement("options")]
    public List<string> Options { get; set; } = new List<string>();

    [BsonElement("correctAnswer")]
    public string CorrectAnswer { get; set; } = string.Empty; // Đáp án đúng [cite: 57]

    [BsonElement("type")]
    public string Type { get; set; } = "mcq"; // Giá trị mặc định: "mcq"

}