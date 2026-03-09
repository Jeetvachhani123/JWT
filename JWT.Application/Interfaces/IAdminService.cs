using JWT.Application.DTOs.Admin;

namespace JWT.Application.Interfaces
{
    public interface IAdminService
    {
        void CreateUser(CreateUserDto dto);
        void DeleteUser(int userId);
        void UpdateUserRole(int userId, int newRole);
        List<object> GetAllUsers();
        void CreateSubject(CreateSubjectDto dto);
        List<object> GetAllSubjects();
        void DeleteSubject(int subjectId);
        void CreateClass(CreateClassDto dto);
        List<object> GetAllClasses();
        void AssignClassTeacher(int classId, int teacherId);
        void AssignTeacherSubject(AssignTeacherSubjectDto dto);
        List<object> GetTeacherSubjects(int teacherId);
        void EnrollStudent(EnrollStudentDto dto);
        List<object> GetStudentsByClass(int classId);
        AdminDashboardDto GetDashboard();
        List<object> GetAllExams();
        void PublishExam(int examId);
        void UnpublishExam(int examId);
    }
}