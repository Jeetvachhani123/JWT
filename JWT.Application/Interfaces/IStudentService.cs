using JWT.Application.DTOs.Student;

namespace JWT.Application.Interfaces
{
    public interface IStudentService
    {
        List<StudentExamDto> GetUpcomingExams(int studentId);
        List<StudentExamDto> GetAvailableExams(int studentId);
        StudentExamDetailsDto GetExamDetails(int examId, int studentId);
        bool CanAttemptExam(int examId, int studentId);
        List<StudentMarksheetDto> GetMyResults(int studentId);
        StudentMarksheetDto GetResultDetails(int resultId, int studentId);
        List<StudentMarksheetDto> GetResultsBySubject(int subjectId, int studentId);
        StudentDashboardDto GetDashboard(int studentId);
        void AttemptExam(int examId, int studentId);
        bool IsExamAlreadyAttempted(int examId, int studentId);
        TakeExamDto GetExamForTaking(int examId, int studentId);
        ExamSubmissionResultDto SubmitExam(SubmitExamDto dto, int studentId);
    }
}