using System.ComponentModel.DataAnnotations;

namespace JWT.Web.Models.Questions
{
    public class CreateQuestionViewModel
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = null!;
        [StringLength(1000)]
        public string? Description { get; set; }
        [Required]
        [StringLength(200)]
        public string OptionA { get; set; } = null!;
        [Required]
        [StringLength(200)]
        public string OptionB { get; set; } = null!;
        [Required]
        [StringLength(200)]
        public string OptionC { get; set; } = null!;
        [Required]
        [StringLength(200)]
        public string OptionD { get; set; } = null!;
        [Required]
        [RegularExpression("A|B|C|D", ErrorMessage = "Correct option must be A, B, C, or D")]
        public string CorrectOption { get; set; } = null!;
        [Required]
        [Range(1, 100)]
        public int Marks { get; set; }
        [Required]
        public int ExamId { get; set; }
    }
}