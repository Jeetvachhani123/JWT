using JWT.Application.DTOs.Teacher;

namespace JWT.Application.Interfaces
{
    public interface ITeacherService
    {
        void CreateQuestion(CreateQuestionDto dto, int createdByUserId);
        List<QuestionDto> GetQuestionsBySubject(int subjectId);
        List<QuestionDto> GetMyQuestions(int teacherId);
        void DeleteQuestion(int questionId, int userId);
        void CreateExam(CreateTeacherExamDto dto, int createdByUserId);
        List<object> GetMyExams(int teacherId);
        List<object> GetAssignedExams(int teacherId);
        void PublishExam(int examId, int userId);
        List<StudentResultDetailDto> GetExamResults(int examId, int userId);
        List<StudentResultDetailDto> GetClassResults(int classId, int userId);
        void UpdateStudentMarks(int resultId, int marks, int userId);
        List<object> GetAssignedClasses(int teacherId);
        List<object> GetAssignedSubjects(int teacherId);
        TeacherDashboardDto GetDashboard(int teacherId);
    }
}