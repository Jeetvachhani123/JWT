using JWT.Application.DTOs.Exam;
using JWT.Application.Interfaces;
using JWT.Domain.Entities;

namespace JWT.Application.Services
{
    public class ExamService : IExamService
    {
        private readonly IExamRepository _examRepo;
        public ExamService(IExamRepository examRepo)
        {
            _examRepo = examRepo;
        }
        public void CreateExam(CreateExamDto dto, int userId)
        {
            if (dto.PassingMarks > dto.TotalMarks)
                throw new ArgumentException("Passing marks cannot be greater than total marks");
            if (dto.EndTime <= dto.StartTime)
                throw new ArgumentException("End time must be after start time");
            if (dto.StartTime < DateTime.UtcNow.AddMinutes(-5)) 
                throw new ArgumentException("Start time cannot be in the past");
            if (dto.TotalMarks < dto.TotalQuestions)
                throw new ArgumentException("Total marks should be at least equal to total questions");
            var minimumDuration = (dto.TotalQuestions * 30) / 60;
            if (dto.DurationInMinutes < minimumDuration)
                throw new ArgumentException($"Duration should be at least {minimumDuration} minutes for {dto.TotalQuestions} questions");
            var exam = new Exam
            {
                Title = dto.Title.Trim(),
                Description = dto.Description.Trim(),
                TotalQuestions = dto.TotalQuestions,
                TotalMarks = dto.TotalMarks,
                PassingMarks = dto.PassingMarks,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                DurationInMinutes = dto.DurationInMinutes,
                SubjectId = dto.SubjectId,
                ClassId = dto.ClassId,
                IsActive = true,
                IsPublished = false, 
                CreatedAt = DateTime.UtcNow,
                CreatedByUserId = userId
            };
            _examRepo.Add(exam);
            _examRepo.Save();
        }
        public ExamDto GetExamById(int id)
        {
            var exam = _examRepo.GetById(id);
            if (exam == null)
                throw new Exception("Exam not found");
            return MapToDto(exam);
        }
        public IEnumerable<ExamDto> GetAllExams()
        {
            return _examRepo.GetAll().Select(e => MapToDto(e)).ToList();
        }
        public IEnumerable<ExamDto> GetActiveExams()
        {
            return _examRepo.GetActiveExams().Select(e => MapToDto(e)).ToList();
        }
        public void UpdateExam(int id, CreateExamDto dto)
        {
            var exam = _examRepo.GetById(id);
            if (exam == null)
                throw new Exception("Exam not found");
            exam.Title = dto.Title;
            exam.Description = dto.Description;
            exam.TotalQuestions = dto.TotalQuestions;
            exam.TotalMarks = dto.TotalMarks;
            exam.PassingMarks = dto.PassingMarks;
            exam.StartTime = dto.StartTime;
            exam.EndTime = dto.EndTime;
            exam.DurationInMinutes = dto.DurationInMinutes;
            exam.SubjectId = dto.SubjectId;
            exam.ClassId = dto.ClassId;
            _examRepo.Update(exam);
            _examRepo.Save();
        }
        public void DeleteExam(int id)
        {
            _examRepo.Delete(id);
            _examRepo.Save();
        }
        private ExamDto MapToDto(Exam exam)
        {
            return new ExamDto
            {
                Id = exam.Id,
                Title = exam.Title,
                Description = exam.Description,
                TotalQuestions = exam.TotalQuestions,
                TotalMarks = exam.TotalMarks,
                PassingMarks = exam.PassingMarks,
                StartTime = exam.StartTime,
                EndTime = exam.EndTime,
                DurationInMinutes = exam.DurationInMinutes,
                IsActive = exam.IsActive,
                CreatedAt = exam.CreatedAt,
                SubjectId = exam.SubjectId,
                ClassId = exam.ClassId
            };
        }
    }
}