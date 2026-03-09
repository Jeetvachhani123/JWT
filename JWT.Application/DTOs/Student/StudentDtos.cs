namespace JWT.Application.DTOs.Student
{
    public class StudentExamDto
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string SubjectName { get; set; }
        public int TotalMarks { get; set; }
        public int PassingMarks { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int DurationInMinutes { get; set; }
        public int TotalQuestions { get; set; }
        public bool IsActive { get; set; }
        public bool IsPublished { get; set; }
        public bool IsAttempted { get; set; }
    }
    public class StudentExamDetailsDto
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string SubjectName { get; set; }
        public required string Description { get; set; }
        public int TotalMarks { get; set; }
        public int TotalQuestions { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int DurationInMinutes { get; set; }
        public List<StudentQuestionDto> Questions { get; set; } = [];
    }
    public class StudentQuestionDto
    {
        public int Id { get; set; }
        public required string Text { get; set; }
        public string? OptionA { get; set; }
        public string? OptionB { get; set; }
        public string? OptionC { get; set; }
        public string? OptionD { get; set; }
        public int Marks { get; set; }
    }
    public class StudentMarksheetDto
    {
        public int ResultId { get; set; }
        public required string ExamTitle { get; set; }
        public required string SubjectName { get; set; }
        public int MarksObtained { get; set; }
        public int TotalMarks { get; set; }
        public decimal Percentage { get; set; }
        public required string Grade { get; set; }
        public bool IsPassed { get; set; }
        public DateTime AttemptedAt { get; set; }
    }
    public class StudentDashboardDto
    {
        public int TotalExamsAttempted { get; set; }
        public int ExamsPassed { get; set; }
        public int ExamsFailed { get; set; }
        public decimal AveragePercentage { get; set; }
        public required string OverallGrade { get; set; }
        public List<StudentMarksheetDto> RecentResults { get; set; } = [];        
        public int UpcomingExamsCount { get; set; }
        public int CompletedExamsCount { get; set; }
        public double AverageScore { get; set; }
        public int TotalResults { get; set; }
    }
}