using JWT.Application.DTOs.Teacher;
using JWT.Application.Interfaces;
using JWT.Domain.Entities;
using JWT.Domain.Enums;

namespace JWT.Application.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly IQuestionRepository _questionRepo;
        private readonly IExamRepository _examRepo;
        private readonly IResultRepository _resultRepo;
        private readonly IExamQuestionRepository _examQuestionRepo;
        private readonly ITeacherSubjectRepository _teacherSubjectRepo;
        private readonly IClassRepository _classRepo;
        private readonly ISubjectRepository _subjectRepo;
        public TeacherService(IQuestionRepository questionRepo,IExamRepository examRepo,IResultRepository resultRepo,IExamQuestionRepository examQuestionRepo,ITeacherSubjectRepository teacherSubjectRepo,IClassRepository classRepo,ISubjectRepository subjectRepo)
        {
            _questionRepo = questionRepo;
            _examRepo = examRepo;
            _resultRepo = resultRepo;
            _examQuestionRepo = examQuestionRepo;
            _teacherSubjectRepo = teacherSubjectRepo;
            _classRepo = classRepo;
            _subjectRepo = subjectRepo;
        }
        public void CreateQuestion(CreateQuestionDto dto, int createdByUserId)
        {
            if (string.IsNullOrWhiteSpace(dto.Text))
                throw new Exception("Question text is required");
            var subject = _subjectRepo.GetById(dto.SubjectId);
            if (subject == null)
                throw new Exception("Subject not found");
            var question = new Question
            {
                SubjectId = dto.SubjectId,
                QuestionType = dto.QuestionType,
                Text = dto.Text,
                OptionA = dto.OptionA,
                OptionB = dto.OptionB,
                OptionC = dto.OptionC,
                OptionD = dto.OptionD,
                CorrectOption = dto.CorrectOption,
                CorrectAnswerText = dto.CorrectAnswerText,
                Marks = dto.Marks,
                Difficulty = dto.Difficulty,
                CreatedByUserId = createdByUserId,
                CreatedAt = DateTime.UtcNow
            };
            _questionRepo.Add(question);
            _questionRepo.Save();
        }
        public List<QuestionDto> GetQuestionsBySubject(int subjectId)
        {
            var questions = _questionRepo.GetBySubjectId(subjectId);
            return questions.Select(q => MapToQuestionDto(q)).ToList();
        }
        public List<QuestionDto> GetMyQuestions(int teacherId)
        {
            var questions = _questionRepo.GetByCreatedUserId(teacherId);
            return questions.Select(q => MapToQuestionDto(q)).ToList();
        }
        public void DeleteQuestion(int questionId, int userId)
        {
            var question = _questionRepo.GetById(questionId);
            if (question == null)
                throw new Exception("Question not found");
            if (question.CreatedByUserId != userId)
                throw new Exception("You can only delete your own questions");
            if (question.ExamQuestions.Any())
                throw new Exception("Cannot delete question used in exams");
            _questionRepo.Delete(questionId);
            _questionRepo.Save();
        }
        public void CreateExam(CreateTeacherExamDto dto, int createdByUserId)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new Exception("Exam title is required");
            var assignment = _teacherSubjectRepo.GetByTeacherId(createdByUserId)
                .FirstOrDefault(a => a.SubjectId == dto.SubjectId && a.ClassId == dto.ClassId);
            if (assignment == null)
                throw new Exception("You are not assigned to teach this subject/class");
            if (dto.QuestionIds == null || dto.QuestionIds.Count == 0)
                throw new Exception("Exam must have at least one question");
            int calculatedTotalMarks = 0;
            var questions = new List<Question>();
            foreach (var questionId in dto.QuestionIds)
            {
                var question = _questionRepo.GetById(questionId);
                if (question == null)
                    throw new Exception($"Question {questionId} not found");
                if (question.SubjectId != dto.SubjectId)
                    throw new Exception($"Question {questionId} belongs to a different subject. All questions must match the exam subject.");
                calculatedTotalMarks += question.Marks;
                questions.Add(question);
            }
            if (dto.PassingMarks < 0)
                throw new Exception("Passing marks must be a positive number");
            if (dto.PassingMarks > calculatedTotalMarks)
                throw new Exception($"Passing marks ({dto.PassingMarks}) cannot exceed total marks ({calculatedTotalMarks})");
            if (dto.StartTime >= dto.EndTime)
                throw new Exception("Exam start time must be before end time");
            var now = DateTime.UtcNow;
            if (dto.StartTime < now.AddMinutes(-5)) 
                throw new Exception("Exam start time cannot be in the past");
            if (dto.DurationInMinutes <= 0)
                throw new Exception("Exam duration must be a positive number");
            var examWindowMinutes = (dto.EndTime - dto.StartTime).TotalMinutes;
            if (dto.DurationInMinutes > examWindowMinutes)
                throw new Exception($"Exam duration ({dto.DurationInMinutes} minutes) cannot exceed the exam time window ({examWindowMinutes} minutes)");
            var exam = new Exam
            {
                Title = dto.Title,
                Description = dto.Description,
                SubjectId = dto.SubjectId,
                ClassId = dto.ClassId,
                TotalMarks = calculatedTotalMarks,  
                PassingMarks = dto.PassingMarks,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                DurationInMinutes = dto.DurationInMinutes,
                CreatedByUserId = createdByUserId,
                IsPublished = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                TotalQuestions = dto.QuestionIds.Count
            };
            _examRepo.Add(exam);
            _examRepo.Save();
            int order = 1;
            foreach (var questionId in dto.QuestionIds)
            {
                var examQuestion = new ExamQuestion
                {
                    ExamId = exam.Id,
                    QuestionId = questionId,
                    QuestionOrder = order++
                };
                _examQuestionRepo.Add(examQuestion);
            }
            _examQuestionRepo.Save();
        }
        public List<object> GetMyExams(int teacherId)
        {
            var exams = _examRepo.GetAll().Where(e => e.CreatedByUserId == teacherId).ToList();
            return exams.Select(e => new
            {
                e.Id,
                e.Title,
                Subject = e.Subject != null ? e.Subject.Name : "N/A",
                Class = e.Class != null ? e.Class.Name : "N/A",
                e.TotalMarks,
                e.TotalQuestions,
                e.IsPublished,
                e.StartTime
            }).Cast<object>().ToList();
        }
        public List<object> GetAssignedExams(int teacherId)
        {
            var assignments = _teacherSubjectRepo.GetByTeacherId(teacherId);
            var exams = new List<object>();
            foreach (var assignment in assignments)
            {
                var assignedExams = _examRepo.GetAll()
                    .Where(e => e.SubjectId == assignment.SubjectId && e.ClassId == assignment.ClassId)
                    .Select(e => new
                    {
                        e.Id,
                        e.Title,
                        Subject = e.Subject != null ? e.Subject.Name : "N/A",
                        Class = e.Class != null ? e.Class.Name : "N/A",
                        e.TotalMarks,
                        CreatedBy = e.CreatedByUser != null ? e.CreatedByUser.FullName : "Unknown",
                        e.IsPublished
                    })
                    .Cast<object>();
                exams.AddRange(assignedExams);
            }
            return exams;
        }
        public void PublishExam(int examId, int userId)
        {
            var exam = _examRepo.GetById(examId);
            if (exam == null)
                throw new Exception("Exam not found");
            if (exam.CreatedByUserId != userId)
                throw new Exception("You can only publish your own exams");
            exam.IsPublished = true;
            _examRepo.Update(exam);
            _examRepo.Save();
        }
        public List<StudentResultDetailDto> GetExamResults(int examId, int userId)
        {
            var exam = _examRepo.GetById(examId);
            if (exam == null)
                throw new Exception("Exam not found");
            if (exam.CreatedByUserId != userId)
                throw new Exception("You can only view results of your own exams");
            var results = _resultRepo.GetAll().Where(r => r.ExamId == examId).ToList();
            return results.Select(r => new StudentResultDetailDto
            {
                StudentId = r.UserId,
                StudentName = r.User.FullName,
                MarksObtained = r.ObtainedMarks,
                Percentage = r.Percentage,
                Grade = r.Grade,
                IsPassed = r.IsPassed
            }).ToList();
        }
        public List<StudentResultDetailDto> GetClassResults(int classId, int userId)
        {
            var classEntity = _classRepo.GetById(classId);
            if (classEntity == null)
                throw new Exception("Class not found");
            var assignment = _teacherSubjectRepo.GetByTeacherId(userId)
                .FirstOrDefault(a => a.ClassId == classId);
            if (assignment == null)
                throw new Exception("You are not assigned to this class");
            var exams = _examRepo.GetAll().Where(e => e.ClassId == classId).Select(e => e.Id).ToList();
            var results = _resultRepo.GetAll().Where(r => exams.Contains(r.ExamId)).ToList();
            return results.Select(r => new StudentResultDetailDto
            {
                StudentId = r.UserId,
                StudentName = r.User.FullName,
                MarksObtained = r.ObtainedMarks,
                Percentage = r.Percentage,
                Grade = r.Grade,
                IsPassed = r.IsPassed
            }).ToList();
        }
        public void UpdateStudentMarks(int resultId, int marks, int userId)
        {
            var result = _resultRepo.GetById(resultId);
            if (result == null)
                throw new Exception("Result not found");
            var exam = _examRepo.GetById(result.ExamId);
            if (exam.CreatedByUserId != userId)
                throw new Exception("You can only update results of your own exams");
            result.ObtainedMarks = marks;
            result.Percentage = Math.Round((decimal)marks / exam.TotalMarks * 100, 2);
            result.IsPassed = marks >= exam.PassingMarks;
            result.Grade = CalculateGrade(result.Percentage);
            _resultRepo.Update(result);
            _resultRepo.Save();
        }
        public List<object> GetAssignedClasses(int teacherId)
        {
            var assignments = _teacherSubjectRepo.GetByTeacherId(teacherId)
                .GroupBy(a => a.ClassId)
                .Select(g => g.First())
                .ToList();
            return assignments.Select(a => new
            {
                a.Class.Id,
                a.Class.Name,
                a.Class.Section,
                StudentCount = a.Class.StudentClasses.Count,
                SubjectsCount = assignments.Count(x => x.ClassId == a.ClassId)
            }).Cast<object>().ToList();
        }
        public List<object> GetAssignedSubjects(int teacherId)
        {
            var assignments = _teacherSubjectRepo.GetByTeacherId(teacherId);
            return assignments.Select(a => new
            {
                a.Subject.Id,
                a.Subject.Name,
                a.Subject.Code,
                ClassName = a.Class.Name,
                QuestionCount = a.Subject.Questions.Count(q => q.CreatedByUserId == teacherId),
                ExamCount = a.Subject.Exams.Count(e => e.ClassId == a.ClassId)
            }).Cast<object>().ToList();
        }
        public TeacherDashboardDto GetDashboard(int teacherId)
        {
            var myExams = _examRepo.GetAll().Where(e => e.CreatedByUserId == teacherId).ToList();
            var myQuestions = _questionRepo.GetByCreatedUserId(teacherId).Count();
            var assignedClasses = _teacherSubjectRepo.GetByTeacherId(teacherId)
                .GroupBy(a => a.ClassId)
                .Select(g => g.First())
                .ToList();
            var assignedSubjects = _teacherSubjectRepo.GetByTeacherId(teacherId).ToList();
            var totalStudents = assignedClasses
                .SelectMany(a => a.Class.StudentClasses)
                .Select(sc => sc.StudentUserId)
                .Distinct()
                .Count();
            var examIds = myExams.Select(e => e.Id).ToList();
            var totalSubmissions = _resultRepo.GetAll()
                .Where(r => examIds.Contains(r.ExamId))
                .Count();
            var publishedExams = myExams.Count(e => e.IsPublished);
            var unpublishedExams = myExams.Count(e => !e.IsPublished);
            return new TeacherDashboardDto
            {
                MyExams = myExams.Count,
                MyQuestions = myQuestions,
                TotalStudents = totalStudents,
                TotalSubmissions = totalSubmissions,
                AssignedClasses = assignedClasses.Count,
                AssignedSubjects = assignedSubjects.Count,
                PublishedExams = publishedExams,
                UnpublishedExams = unpublishedExams
            };
        }
        private QuestionDto MapToQuestionDto(Question q)
        {
            return new QuestionDto
            {
                Id = q.Id,
                Text = q.Text,
                QuestionType = q.QuestionType,
                OptionA = q.OptionA,
                OptionB = q.OptionB,
                OptionC = q.OptionC,
                OptionD = q.OptionD,
                CorrectOption = q.CorrectOption,
                CorrectAnswerText = q.CorrectAnswerText,
                Marks = q.Marks,
                Difficulty = q.Difficulty
            };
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
    }
}