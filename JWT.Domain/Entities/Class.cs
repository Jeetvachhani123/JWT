namespace JWT.Domain.Entities
{
    public class Class
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Section { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;        
        public int? ClassTeacherId { get; set; }
        public User? ClassTeacher { get; set; }
        public ICollection<StudentClass> StudentClasses { get; set; } = [];
        public ICollection<TeacherSubject> TeacherSubjects { get; set; } = [];
        public ICollection<Exam> Exams { get; set; } = [];
    }
}