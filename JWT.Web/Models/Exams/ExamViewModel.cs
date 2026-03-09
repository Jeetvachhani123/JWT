namespace JWT.Web.Models.Exams;

public class ExamViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int TotalQuestions { get; set; }
    public int TotalMarks { get; set; }
    public int PassingMarks { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int DurationInMinutes { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? SubjectId { get; set; }
    public int? ClassId { get; set; }
}