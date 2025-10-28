using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;

namespace ELAPI.Models
{
    public class Lesson
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("title")]
        public string Title { get; set; } = string.Empty;

        [BsonElement("content")]
        public List<string> Content { get; set; } = new List<string>();

        [BsonElement("skillType")]
        public string SkillType { get; set; } = string.Empty;

        [BsonElement("testId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? TestId { get; set; }

        // 🆕 Thêm trường này để lưu ID file audio
        [BsonElement("audioFileId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? AudioFileId { get; set; }

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
