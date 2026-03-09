namespace JWT.Application.DTOs.Admin
{
    public class CreateUserDto
    {
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public int Role { get; set; } 
    }
    public class AssignTeacherSubjectDto
    {
        public int TeacherId { get; set; }
        public int SubjectId { get; set; }
        public int ClassId { get; set; }
    }
    public class EnrollStudentDto
    {
        public int StudentId { get; set; }
        public int ClassId { get; set; }
    }
    public class CreateSubjectDto
    {
        public required string Name { get; set; }
        public required string Code { get; set; }
        public required string Description { get; set; }
        public int Credits { get; set; }
    }
    public class CreateClassDto
    {
        public required string Name { get; set; }
        public required string Section { get; set; }
        public int Capacity { get; set; }
        public int? ClassTeacherId { get; set; }
    }
    public class AdminDashboardDto
    {
        public int TotalUsers { get; set; }
        public int TotalStudents { get; set; }
        public int TotalTeachers { get; set; }
        public int TotalClasses { get; set; }
        public int TotalExams { get; set; }
        public int TotalSubjects { get; set; }
        public decimal AveragePassPercentage { get; set; }
    }
}