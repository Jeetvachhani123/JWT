using JWT.Application.DTOs.Results;

namespace JWT.Application.Interfaces
{
    public interface IResultService
    {
        void SubmitResult(SubmitResultDto dto, int studentId);
        ResultDto GetResultById(int id);
        IEnumerable<ResultDto> GetStudentResults(int studentId);
        IEnumerable<ResultDto> GetExamResults(int examId);
    }
}