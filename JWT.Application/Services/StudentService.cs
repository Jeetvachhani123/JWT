using JWT.Application.DTOs.Student;
using JWT.Application.Interfaces;
using JWT.Domain.Entities;
using JWT.Domain.Enums;

namespace JWT.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IExamRepository _examRepo;
        private readonly IResultRepository _resultRepo;
        private readonly IStudentClassRepository _studentClassRepo;
        private readonly IExamQuestionRepository _examQuestionRepo;
        private readonly IStudentAnswerRepository _studentAnswerRepo;
        private readonly IQuestionRepository _questionRepo;
        public StudentService(IExamRepository examRepo, IResultRepository resultRepo, IStudentClassRepository studentClassRepo, IExamQuestionRepository examQuestionRepo, IStudentAnswerRepository studentAnswerRepo, IQuestionRepository questionRepo)
        {
            _examRepo = examRepo;
            _resultRepo = resultRepo;
            _studentClassRepo = studentClassRepo;
            _examQuestionRepo = examQuestionRepo;
            _studentAnswerRepo = studentAnswerRepo;
            _questionRepo = questionRepo;
        }
        public List<StudentExamDto> GetUpcomingExams(int studentId)
        {
            var studentClasses = _studentClassRepo.GetByStudentId(studentId);
            var classIds = studentClasses.Select(sc => sc.ClassId).ToList();
            var now = DateTime.Now;
            var exams = _examRepo.GetAll()
                .Where(e => e.IsActive &&
                            e.IsPublished &&
                            e.StartTime > now &&
                            (!e.ClassId.HasValue || classIds.Contains(e.ClassId.Value)))
                .OrderBy(e => e.StartTime)
                .ToList();
            return exams.Select(e => MapToStudentExamDto(e, studentId)).ToList();
        }
        public List<StudentExamDto> GetAvailableExams(int studentId)
        {
            var studentClasses = _studentClassRepo.GetByStudentId(studentId);
            var classIds = studentClasses.Select(sc => sc.ClassId).ToList();
            var now = DateTime.Now;
            var exams = _examRepo.GetAll()
                .Where(e => e.IsActive &&
                            e.IsPublished &&
                            e.StartTime <= now &&
                            e.EndTime >= now &&
                            (!e.ClassId.HasValue || classIds.Contains(e.ClassId.Value)))
                .ToList();
            var availableExams = exams
                .Where(e => !IsExamAlreadyAttempted(e.Id, studentId))
                .OrderBy(e => e.EndTime)
                .ToList();
            return availableExams.Select(e => MapToStudentExamDto(e, studentId)).ToList();
        }
        public StudentExamDetailsDto GetExamDetails(int examId, int studentId)
        {
            var exam = _examRepo.GetById(examId);
            if (exam == null)
                throw new Exception("Exam not found");
            if (!exam.IsPublished)
                throw new Exception("This exam is not yet published");
            if (exam.ClassId.HasValue)
            {
                var enrollment = _studentClassRepo.GetByStudentAndClass(studentId, exam.ClassId.Value);
                if (enrollment == null)
                    throw new Exception("You are not enrolled in the class for this exam");
            }
            var examQuestions = _examQuestionRepo.GetByExamId(examId);
            var questions = examQuestions.Select(eq => new StudentQuestionDto
            {
                Id = eq.Question.Id,
                Text = eq.Question.Text,
                OptionA = eq.Question.OptionA,
                OptionB = eq.Question.OptionB,
                OptionC = eq.Question.OptionC,
                OptionD = eq.Question.OptionD,
                Marks = eq.Question.Marks
            }).ToList();
            return new StudentExamDetailsDto
            {
                Id = exam.Id,
                Title = exam.Title,
                SubjectName = exam.Subject?.Name ?? "N/A",
                Description = exam.Description,
                TotalMarks = exam.TotalMarks,
                TotalQuestions = exam.TotalQuestions,
                StartTime = exam.StartTime,
                EndTime = exam.EndTime,
                DurationInMinutes = exam.DurationInMinutes,
                Questions = questions
            };
        }
        public bool CanAttemptExam(int examId, int studentId)
        {
            var exam = _examRepo.GetById(examId);
            if (exam == null)
                throw new Exception("Exam not found");
            if (!exam.IsPublished)
                return false;
            var now = DateTime.Now;
            if (now < exam.StartTime || now > exam.EndTime)
                return false;
            var result = _resultRepo.GetAll()
                .FirstOrDefault(r => r.ExamId == examId && r.UserId == studentId);
            if (result != null)
                return false;
            if (!exam.ClassId.HasValue)
                return true;
            var enrollment = _studentClassRepo.GetByStudentAndClass(studentId, exam.ClassId.Value);
            return enrollment != null;
        }
        public List<StudentMarksheetDto> GetMyResults(int studentId)
        {
            var results = _resultRepo.GetAll()
                .Where(r => r.UserId == studentId)
                .OrderByDescending(r => r.AttemptedAt)
                .ToList();
            return results.Select(r => MapToStudentMarksheetDto(r)).ToList();
        }
        public StudentMarksheetDto GetResultDetails(int resultId, int studentId)
        {
            var result = _resultRepo.GetById(resultId);
            if (result == null)
                throw new Exception("Result not found");
            if (result.UserId != studentId)
                throw new Exception("You can only view your own results");
            return MapToStudentMarksheetDto(result);
        }
        public List<StudentMarksheetDto> GetResultsBySubject(int subjectId, int studentId)
        {
            var results = _resultRepo.GetAll()
                .Where(r => r.UserId == studentId &&
                           r.Exam.SubjectId == subjectId)
                .OrderByDescending(r => r.AttemptedAt)
                .ToList();
            return results.Select(r => MapToStudentMarksheetDto(r)).ToList();
        }
        public StudentDashboardDto GetDashboard(int studentId)
        {
            var results = _resultRepo.GetAll()
                .Where(r => r.UserId == studentId)
                .ToList();
            var totalAttempted = results.Count();
            var totalPassed = results.Count(r => r.IsPassed);
            var totalFailed = totalAttempted - totalPassed;
            var averagePercentage = totalAttempted > 0
                ? results.Average(r => r.Percentage)
                : 0;
            var overallGrade = CalculateGrade(averagePercentage);
            var recentResults = results
                .OrderByDescending(r => r.AttemptedAt)
                .Take(5)
                .Select(r => MapToStudentMarksheetDto(r))
                .ToList();
            var upcomingExams = GetUpcomingExams(studentId);
            var availableExams = GetAvailableExams(studentId);
            return new StudentDashboardDto
            {
                TotalExamsAttempted = totalAttempted,
                ExamsPassed = totalPassed,
                ExamsFailed = totalFailed,
                AveragePercentage = Math.Round(averagePercentage, 2),
                OverallGrade = overallGrade,
                RecentResults = recentResults,
                UpcomingExamsCount = upcomingExams.Count,
                CompletedExamsCount = totalAttempted,
                AverageScore = (double)averagePercentage,
                TotalResults = totalAttempted
            };
        }
        public void AttemptExam(int examId, int studentId)
        {
            if (!CanAttemptExam(examId, studentId))
                throw new Exception("You cannot attempt this exam");
            var exam = _examRepo.GetById(examId);
        }
        public bool IsExamAlreadyAttempted(int examId, int studentId)
        {
            var result = _resultRepo.GetAll()
                .FirstOrDefault(r => r.ExamId == examId && r.UserId == studentId);
            return result != null;
        }
        public TakeExamDto GetExamForTaking(int examId, int studentId)
        {
            if (!CanAttemptExam(examId, studentId))
                throw new Exception("You cannot take this exam");
            var exam = _examRepo.GetById(examId);
            var examQuestions = _examQuestionRepo.GetByExamId(examId);
            return new TakeExamDto
            {
                ExamId = exam.Id,
                Title = exam.Title,
                Description = exam.Description,
                SubjectName = exam.Subject?.Name ?? "N/A",
                DurationInMinutes = exam.DurationInMinutes,
                TotalMarks = exam.TotalMarks,
                PassingMarks = exam.PassingMarks,
                StartTime = exam.StartTime,
                EndTime = exam.EndTime,
                Questions = examQuestions.Select(eq => new ExamQuestionDto
                {
                    QuestionId = eq.Question.Id,
                    Text = eq.Question.Text,
                    OptionA = eq.Question.OptionA,
                    OptionB = eq.Question.OptionB,
                    OptionC = eq.Question.OptionC,
                    OptionD = eq.Question.OptionD,
                    Marks = eq.Question.Marks
                }).ToList()
            };
        }
        public ExamSubmissionResultDto SubmitExam(SubmitExamDto dto, int studentId)
        {
            if (IsExamAlreadyAttempted(dto.ExamId, studentId))
                throw new Exception("You have already attempted this exam");
            var exam = _examRepo.GetById(dto.ExamId);
            if (exam == null)
                throw new Exception("Exam not found");
            var now = DateTime.Now;
            if (now > exam.EndTime)
                throw new Exception("Exam has ended");
            var examQuestions = _examQuestionRepo.GetByExamId(dto.ExamId);
            var questionIds = examQuestions.Select(eq => eq.QuestionId).ToList();
            int totalMarks = 0;
            int obtainedMarks = 0;
            int correctCount = 0;
            int wrongCount = 0;
            int unanswered = 0;
            var result = new Result
            {
                UserId = studentId,
                ExamId = dto.ExamId,
                AttemptedAt = DateTime.UtcNow
            };
            _resultRepo.Add(result);
            _resultRepo.Save();
            var studentAnswers = new List<StudentAnswer>();
            foreach (var eq in examQuestions)
            {
                var question = eq.Question;
                totalMarks += question.Marks;
                var submittedAnswer = dto.Answers.FirstOrDefault(a => a.QuestionId == question.Id);
                var selectedOption = submittedAnswer?.SelectedOption;
                bool isCorrect = false;
                if (question.QuestionType == QuestionType.MultipleChoice)
                {
                    isCorrect = !string.IsNullOrEmpty(selectedOption) &&
                               !string.IsNullOrEmpty(question.CorrectOption) &&
                               string.Equals(selectedOption.Trim(), question.CorrectOption.Trim(), StringComparison.OrdinalIgnoreCase);
                }
                else if (question.QuestionType == QuestionType.Descriptive)
                {
                    isCorrect = false;
                }
                int marksObtained = isCorrect ? question.Marks : 0;
                if (string.IsNullOrEmpty(selectedOption))
                    unanswered++;
                else if (isCorrect)
                    correctCount++;
                else
                    wrongCount++;
                obtainedMarks += marksObtained;
                studentAnswers.Add(new StudentAnswer
                {
                    ResultId = result.Id,
                    QuestionId = question.Id,
                    SelectedOption = selectedOption,
                    IsCorrect = question.QuestionType == QuestionType.MultipleChoice ? isCorrect : null,
                    MarksObtained = marksObtained,
                    AnsweredAt = DateTime.UtcNow
                });
            }
            _studentAnswerRepo.AddRange(studentAnswers);
            _studentAnswerRepo.Save();
            decimal percentage = totalMarks > 0 ? (decimal)obtainedMarks / totalMarks * 100 : 0;
            bool isPassed = obtainedMarks >= exam.PassingMarks;
            string grade = CalculateGrade(percentage);
            result.ObtainedMarks = obtainedMarks;
            result.Percentage = Math.Round(percentage, 2);
            result.IsPassed = isPassed;
            result.Grade = grade;
            _resultRepo.Update(result);
            _resultRepo.Save();
            return new ExamSubmissionResultDto
            {
                ResultId = result.Id,
                TotalQuestions = examQuestions.Count,
                CorrectAnswers = correctCount,
                WrongAnswers = wrongCount,
                Unanswered = unanswered,
                TotalMarks = totalMarks,
                ObtainedMarks = obtainedMarks,
                Percentage = Math.Round(percentage, 2),
                IsPassed = isPassed,
                Grade = grade
            };
        }
        private StudentExamDto MapToStudentExamDto(Domain.Entities.Exam exam, int studentId)
        {
            var alreadyAttempted = IsExamAlreadyAttempted(exam.Id, studentId);
            var totalQuestions = exam.ExamQuestions?.Count ?? 0;
            return new StudentExamDto
            {
                Id = exam.Id,
                Title = exam.Title,
                SubjectName = exam.Subject?.Name ?? "N/A",
                TotalMarks = exam.TotalMarks,
                PassingMarks = exam.PassingMarks,
                StartTime = exam.StartTime,
                EndTime = exam.EndTime,
                DurationInMinutes = exam.DurationInMinutes,
                TotalQuestions = totalQuestions,
                IsActive = exam.IsActive,
                IsPublished = exam.IsPublished,
                IsAttempted = alreadyAttempted
            };
        }
        private static StudentMarksheetDto MapToStudentMarksheetDto(Domain.Entities.Result result)
        {
            return new StudentMarksheetDto
            {
                ResultId = result.Id,
                ExamTitle = result.Exam?.Title ?? "Unknown",
                SubjectName = result.Exam?.Subject?.Name ?? "N/A",
                MarksObtained = result.ObtainedMarks,
                TotalMarks = result.Exam?.TotalMarks ?? 0,
                Percentage = result.Percentage,
                Grade = result.Grade,
                IsPassed = result.IsPassed,
                AttemptedAt = result.AttemptedAt
            };
        }
        private static string CalculateGrade(decimal percentage)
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
    }
}