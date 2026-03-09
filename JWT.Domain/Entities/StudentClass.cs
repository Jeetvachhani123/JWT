namespace JWT.Domain.Entities
{
    public class StudentClass
    {
        public int Id { get; set; }
        public int StudentUserId { get; set; }
        public int ClassId { get; set; }
        public DateTime EnrolledDate { get; set; } = DateTime.UtcNow;
        public User? StudentUser { get; set; }
        public Class? Class { get; set; }
    }
}