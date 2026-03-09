namespace JWT.Domain.Entities
{
    public class Subject
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Credits { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<Exam> Exams { get; set; } = [];
        public ICollection<TeacherSubject> TeacherSubjects { get; set; } = [];
        public ICollection<Question> Questions { get; set; } = [];
    }
}