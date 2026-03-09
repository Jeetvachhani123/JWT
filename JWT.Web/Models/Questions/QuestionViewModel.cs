namespace JWT.Web.Models.Questions
{
    public class QuestionViewModel
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? OptionA { get; set; }
        public string? OptionB { get; set; }
        public string? OptionC { get; set; }
        public string? OptionD { get; set; }
        public string? CorrectOption { get; set; } 
        public int Marks { get; set; }
        public int ExamId { get; set; }
    }
}