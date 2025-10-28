using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ELAPI.DTOs
{
    public class LessonDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        public List<string> Content { get; set; } = new List<string>();

        public string SkillType { get; set; } = string.Empty;

        public string? TestId { get; set; }

        public string? AudioFileId { get; set; }
    }
}
 