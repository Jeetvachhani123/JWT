namespace JWT.Domain.Entities
{
    public class TeacherSubject
    {
        public int Id { get; set; }
        public int TeacherId { get; set; }
        public int SubjectId { get; set; }
        public int ClassId { get; set; }
        public DateTime AssignedDate { get; set; } = DateTime.UtcNow;
        public User? Teacher { get; set; }
        public Subject? Subject { get; set; }
        public Class? Class { get; set; }
    }
}