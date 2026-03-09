namespace JWT.Application.DTOs.Results
{
    public class ResultDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int ExamId { get; set; }
        public string ExamTitle { get; set; } = string.Empty;
        public int ObtainedMarks { get; set; }
        public int TotalMarks { get; set; }
        public decimal Percentage { get; set; }
        public bool IsPassed { get; set; }
        public string Grade { get; set; } = string.Empty;
        public DateTime AttemptedAt { get; set; }
    }
}