namespace JWT.Domain.Entities
{
    public class Student
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public int GradeLevel { get; set; }
        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;
        public ICollection<Result> ExamResults { get; set; } = [];
    }
}