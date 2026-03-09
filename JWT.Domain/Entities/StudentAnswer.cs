namespace JWT.Domain.Entities
{
    public class StudentAnswer
    {
        public int Id { get; set; }
        public int ResultId { get; set; }
        public int QuestionId { get; set; }
        public string? SelectedOption { get; set; }
        public string? AnswerText { get; set; }       
        public bool? IsCorrect { get; set; }
        public int MarksObtained { get; set; }
        public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;
        public Result Result { get; set; } = null!;
        public Question Question { get; set; } = null!;
    }
}