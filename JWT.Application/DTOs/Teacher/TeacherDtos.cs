using JWT.Domain.Enums;

namespace JWT.Application.DTOs.Teacher
{
    public class CreateQuestionDto
    {
        public int SubjectId { get; set; }
        public required string Text { get; set; }
        public QuestionType QuestionType { get; set; } = QuestionType.MultipleChoice;
        public string? OptionA { get; set; }
        public string? OptionB { get; set; }
        public string? OptionC { get; set; }
        public string? OptionD { get; set; }
        public string? CorrectOption { get; set; }
        public string? CorrectAnswerText { get; set; }
        public int Marks { get; set; }
        public string Difficulty { get; set; } = string.Empty; 
    }
    public class CreateTeacherExamDto
    {
        public required string Title { get; set; }
        public required string Description { get; set; }
        public int SubjectId { get; set; }
        public int ClassId { get; set; }
        public int TotalMarks { get; set; }
        public int PassingMarks { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int DurationInMinutes { get; set; }
        public List<int> QuestionIds { get; set; } = [];
    }
    public class QuestionDto
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public QuestionType QuestionType { get; set; }
        public string? OptionA { get; set; }
        public string? OptionB { get; set; }
        public string? OptionC { get; set; }
        public string? OptionD { get; set; }
        public string? CorrectOption { get; set; }
        public string? CorrectAnswerText { get; set; }
        public int Marks { get; set; }
        public string Difficulty { get; set; } = string.Empty;
    }
    public class StudentResultDetailDto
    {
        public int StudentId { get; set; }
        public required string StudentName { get; set; }
        public int MarksObtained { get; set; }
        public decimal Percentage { get; set; }
        public required string Grade { get; set; }
        public bool IsPassed { get; set; }
    }
    public class TeacherDashboardDto
    {
        public int MyExams { get; set; }
        public int MyQuestions { get; set; }
        public int TotalStudents { get; set; }
        public int TotalSubmissions { get; set; }
        public int AssignedClasses { get; set; }
        public int AssignedSubjects { get; set; }
        public int PublishedExams { get; set; }
        public int UnpublishedExams { get; set; }
    }
}