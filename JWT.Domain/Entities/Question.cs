using JWT.Domain.Enums;

namespace JWT.Domain.Entities
{
    public class Question
    {
        public int Id { get; set; }
        public int SubjectId { get; set; }
        public string Text { get; set; } = string.Empty;
        public string? OptionA { get; set; }
        public string? OptionB { get; set; }
        public string? OptionC { get; set; }
        public string? OptionD { get; set; }
        public string? CorrectOption { get; set; }
        public string? CorrectAnswerText { get; set; }
        public QuestionType QuestionType { get; set; } = QuestionType.MultipleChoice;
        public int Marks { get; set; }
        public string Difficulty { get; set; } = string.Empty;
        public int CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Subject Subject { get; set; } = null!;
        public User CreatedByUser { get; set; } = null!;
        public ICollection<ExamQuestion> ExamQuestions { get; set; } = new List<ExamQuestion>();
    }
}