using JWT.Application.DTOs.Results;
using JWT.Application.Interfaces;
using JWT.Domain.Entities;

namespace JWT.Application.Services
{
    public class ResultService : IResultService
    {
        private readonly IResultRepository _resultRepo;
        private readonly IExamRepository _examRepo;
        public ResultService(IResultRepository resultRepo, IExamRepository examRepo)
        {
            _resultRepo = resultRepo;
            _examRepo = examRepo;
        }
        public void SubmitResult(SubmitResultDto dto, int studentId)
        {
            var exam = _examRepo.GetById(dto.ExamId);
            if (exam == null)
                throw new Exception("Exam not found");
            var percentage = (decimal)dto.ObtainedMarks / exam.TotalMarks * 100;
            var isPassed = dto.ObtainedMarks >= exam.PassingMarks;
            var grade = CalculateGrade(percentage);
            var result = new Result
            {
                UserId = studentId,  
                ExamId = dto.ExamId,
                ObtainedMarks = dto.ObtainedMarks,
                Percentage = Math.Round(percentage, 2),
                IsPassed = isPassed,
                Grade = grade,
                AttemptedAt = DateTime.UtcNow
            };
            _resultRepo.Add(result);
            _resultRepo.Save();
        }
        public ResultDto GetResultById(int id)
        {
            var result = _resultRepo.GetById(id);
            if (result == null)
                throw new Exception("Result not found");
            return MapToDto(result);
        }
        public IEnumerable<ResultDto> GetStudentResults(int studentId)
        {
            return _resultRepo.GetByUserId(studentId).Select(r => MapToDto(r)).ToList();  
        }
        public IEnumerable<ResultDto> GetExamResults(int examId)
        {
            return _resultRepo.GetByExamId(examId).Select(r => MapToDto(r)).ToList();
        }
        private string CalculateGrade(decimal percentage)
        {
            return percentage switch
            {
                >= 90 => "A+",
                >= 80 => "A",
                >= 70 => "B",
                >= 60 => "C",
                >= 50 => "D",
                _ => "F"
            };
        }
        private ResultDto MapToDto(Result result)
        {
            return new ResultDto
            {
                Id = result.Id,
                StudentId = result.UserId,  
                ExamId = result.ExamId,
                ExamTitle = result.Exam?.Title ?? string.Empty,
                ObtainedMarks = result.ObtainedMarks,
                TotalMarks = result.Exam?.TotalMarks ?? 0,
                Percentage = result.Percentage,
                IsPassed = result.IsPassed,
                Grade = result.Grade,
                AttemptedAt = result.AttemptedAt
            };
        }
    }
}