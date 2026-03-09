using JWT.Application.DTOs.Exam;

namespace JWT.Application.Interfaces
{
    public interface IExamService
    {
        void CreateExam(CreateExamDto dto, int userId);
        ExamDto GetExamById(int id);
        IEnumerable<ExamDto> GetAllExams();
        IEnumerable<ExamDto> GetActiveExams();
        void UpdateExam(int id, CreateExamDto dto);
        void DeleteExam(int id);
    }
}