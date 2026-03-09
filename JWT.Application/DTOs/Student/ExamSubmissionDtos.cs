namespace JWT.Application.DTOs.Student
{
    public class SubmitExamDto
    {
        public int ExamId { get; set; }
        public List<AnswerDto> Answers { get; set; } = [];
    }
    public class AnswerDto
    {
        public int QuestionId { get; set; }
        public string? SelectedOption { get; set; } 
    }
    public class ExamSubmissionResultDto
    {
        public int ResultId { get; set; }
        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }
        public int WrongAnswers { get; set; }
        public int Unanswered { get; set; }
        public int TotalMarks { get; set; }
        public int ObtainedMarks { get; set; }
        public decimal Percentage { get; set; }
        public bool IsPassed { get; set; }
        public string Grade { get; set; } = string.Empty;
    }
    public class ExamQuestionDto
    {
        public int QuestionId { get; set; }
        public string Text { get; set; } = string.Empty;
        public string? OptionA { get; set; }
        public string? OptionB { get; set; }
        public string? OptionC { get; set; }
        public string? OptionD { get; set; }
        public int Marks { get; set; }
    }
    public class TakeExamDto
    {
        public int ExamId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public int DurationInMinutes { get; set; }
        public int TotalMarks { get; set; }
        public int PassingMarks { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public List<ExamQuestionDto> Questions { get; set; } = [];
    }
}