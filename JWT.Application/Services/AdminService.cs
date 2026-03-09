using JWT.Application.DTOs.Admin;
using JWT.Application.Interfaces;
using JWT.Domain.Entities;
using JWT.Domain.Enums;
using System;
using System.Linq;

namespace JWT.Application.Services
{
    public class AdminService : IAdminService
    {
        private readonly IUserRepository _userRepo;
        private readonly IExamRepository _examRepo;
        private readonly IResultRepository _resultRepo;
        private readonly ISubjectRepository _subjectRepo;
        private readonly IClassRepository _classRepo;
        private readonly ITeacherSubjectRepository _teacherSubjectRepo;
        private readonly IStudentClassRepository _studentClassRepo;
        private readonly IJwtService _jwtService;
        public AdminService(
            IUserRepository userRepo,
            IExamRepository examRepo,
            IResultRepository resultRepo,
            ISubjectRepository subjectRepo,
            IClassRepository classRepo,
            ITeacherSubjectRepository teacherSubjectRepo,
            IStudentClassRepository studentClassRepo,
            IJwtService jwtService)
        {
            _userRepo = userRepo;
            _examRepo = examRepo;
            _resultRepo = resultRepo;
            _subjectRepo = subjectRepo;
            _classRepo = classRepo;
            _teacherSubjectRepo = teacherSubjectRepo;
            _studentClassRepo = studentClassRepo;
            _jwtService = jwtService;
        }
        public void CreateUser(CreateUserDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new Exception("Email is required");
            var existingUser = _userRepo.GetByEmail(dto.Email);
            if (existingUser != null)
                throw new Exception("Email already exists");
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = hashedPassword,
                Role = (UserRole)dto.Role,
                CreatedAt = DateTime.UtcNow
            };
            _userRepo.Add(user);
            _userRepo.Save();
        }
        public void DeleteUser(int userId)
        {
            var user = _userRepo.GetById(userId);
            if (user == null)
                throw new Exception("User not found");
            _userRepo.Delete(userId);
            _userRepo.Save();
        }
        public void UpdateUserRole(int userId, int newRole)
        {
            var user = _userRepo.GetById(userId);
            if (user == null)
                throw new Exception("User not found");
            user.Role = (UserRole)newRole;
            _userRepo.Update(user);
            _userRepo.Save();
        }
        public List<object> GetAllUsers()
        {
            var users = _userRepo.GetAll();
            return users.Select(u => new
            {
                u.Id,
                u.FullName,
                u.Email,
                Role = u.Role.ToString(),
                u.CreatedAt
            }).Cast<object>().ToList();
        }
        public void CreateSubject(CreateSubjectDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Code))
                throw new Exception("Subject name and code are required");
            var subject = new Subject
            {
                Name = dto.Name,
                Code = dto.Code,
                Description = dto.Description,
                Credits = dto.Credits,
                CreatedAt = DateTime.UtcNow
            };
            _subjectRepo.Add(subject);
            _subjectRepo.Save();
        }
        public List<object> GetAllSubjects()
        {
            var subjects = _subjectRepo.GetAll();
            return subjects.Select(s => new
            {
                s.Id,
                s.Name,
                s.Code,
                s.Description,
                s.Credits,
                ExamCount = s.Exams.Count,
                QuestionCount = s.Questions.Count
            }).Cast<object>().ToList();
        }
        public void DeleteSubject(int subjectId)
        {
            var subject = _subjectRepo.GetById(subjectId);
            if (subject == null)
                throw new Exception("Subject not found");
            _subjectRepo.Delete(subjectId);
            _subjectRepo.Save();
        }
        public void CreateClass(CreateClassDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new Exception("Class name is required");
            var classEntity = new Class
            {
                Name = dto.Name,
                Section = dto.Section,
                Capacity = dto.Capacity,
                ClassTeacherId = dto.ClassTeacherId,
                CreatedAt = DateTime.UtcNow
            };
            _classRepo.Add(classEntity);
            _classRepo.Save();
        }
        public List<object> GetAllClasses()
        {
            var classes = _classRepo.GetAll();
            return classes.Select(c => new
            {
                c.Id,
                c.Name,
                c.Section,
                c.Capacity,
                ClassTeacher = c.ClassTeacher != null ? c.ClassTeacher.FullName : "Not Assigned",
                StudentCount = c.StudentClasses.Count,
                ExamCount = c.Exams.Count
            }).Cast<object>().ToList();
        }
        public void AssignClassTeacher(int classId, int teacherId)
        {
            var classEntity = _classRepo.GetById(classId);
            if (classEntity == null)
                throw new Exception("Class not found");
            var teacher = _userRepo.GetById(teacherId);
            if (teacher == null || teacher.Role != UserRole.Teacher)
                throw new Exception("Invalid teacher");
            classEntity.ClassTeacherId = teacherId;
            _classRepo.Update(classEntity);
            _classRepo.Save();
        }
        public void AssignTeacherSubject(AssignTeacherSubjectDto dto)
        {
            var teacher = _userRepo.GetById(dto.TeacherId);
            if (teacher == null || teacher.Role != UserRole.Teacher)
                throw new Exception("Invalid teacher");
            var subject = _subjectRepo.GetById(dto.SubjectId);
            if (subject == null)
                throw new Exception("Subject not found");
            var classEntity = _classRepo.GetById(dto.ClassId);
            if (classEntity == null)
                throw new Exception("Class not found");
            var assignment = new TeacherSubject
            {
                TeacherId = dto.TeacherId,
                SubjectId = dto.SubjectId,
                ClassId = dto.ClassId,
                AssignedDate = DateTime.UtcNow
            };
            _teacherSubjectRepo.Add(assignment);
            _teacherSubjectRepo.Save();
        }
        public List<object> GetTeacherSubjects(int teacherId)
        {
            var assignments = _teacherSubjectRepo.GetByTeacherId(teacherId);
            return assignments.Select(a => new
            {
                a.Id,
                SubjectName = a.Subject.Name,
                ClassName = a.Class.Name,
                a.AssignedDate
            }).Cast<object>().ToList();
        }
        public void EnrollStudent(EnrollStudentDto dto)
        {
            var student = _userRepo.GetById(dto.StudentId);
            if (student == null || student.Role != UserRole.Student)
                throw new Exception("Invalid student");
            var classEntity = _classRepo.GetById(dto.ClassId);
            if (classEntity == null)
                throw new Exception("Class not found");
            var existing = _studentClassRepo.GetByStudentAndClass(dto.StudentId, dto.ClassId);
            if (existing != null)
                throw new Exception("Student already enrolled in this class");
            var enrollment = new StudentClass
            {
                StudentUserId = dto.StudentId,
                ClassId = dto.ClassId,
                EnrolledDate = DateTime.UtcNow
            };
            _studentClassRepo.Add(enrollment);
            _studentClassRepo.Save();
        }
        public List<object> GetStudentsByClass(int classId)
        {
            var enrollments = _studentClassRepo.GetByClassId(classId);
            return enrollments.Select(e => new
            {
                e.StudentUser.Id,
                Name = e.StudentUser.FullName,
                Email = e.StudentUser.Email,
                e.EnrolledDate
            }).Cast<object>().ToList();
        }
        public List<object> GetAllExams()
        {
            var exams = _examRepo.GetAll();
            return exams.Select(e => new
            {
                e.Id,
                e.Title,
                Subject = e.Subject != null ? e.Subject.Name : "N/A",
                Class = e.Class != null ? e.Class.Name : "N/A",
                e.TotalMarks,
                e.PassingMarks,
                CreatedBy = e.CreatedByUser != null ? e.CreatedByUser.FullName : "Unknown",
                e.IsPublished,
                e.IsActive,
                e.StartTime
            }).Cast<object>().ToList();
        }
        public void PublishExam(int examId)
        {
            var exam = _examRepo.GetById(examId);
            if (exam == null)
                throw new Exception("Exam not found");
            exam.IsPublished = true;
            _examRepo.Update(exam);
            _examRepo.Save();
        }
        public void UnpublishExam(int examId)
        {
            var exam = _examRepo.GetById(examId);
            if (exam == null)
                throw new Exception("Exam not found");
            exam.IsPublished = false;
            _examRepo.Update(exam);
            _examRepo.Save();
        }
        public AdminDashboardDto GetDashboard()
        {
            var allUsers = _userRepo.GetAll();
            var totalUsers = allUsers.Count();
            var totalStudents = allUsers.Count(u => u.Role == UserRole.Student);
            var totalTeachers = allUsers.Count(u => u.Role == UserRole.Teacher);
            var totalExams = _examRepo.GetAll().Count();
            var totalSubjects = _subjectRepo.GetAll().Count();
            var totalClasses = _classRepo.GetAll().Count();
            var allResults = _resultRepo.GetAll();            
            var passedResults = allResults.Count(r => r.IsPassed);
            var totalResults = allResults.Count();
            var averagePassPercentage = totalResults > 0 ? (decimal)passedResults / totalResults * 100 : 0;
            return new AdminDashboardDto
            {
                TotalUsers = totalUsers,
                TotalStudents = totalStudents,
                TotalTeachers = totalTeachers,
                TotalClasses = totalClasses,
                TotalExams = totalExams,
                TotalSubjects = totalSubjects,
                AveragePassPercentage = Math.Round(averagePassPercentage, 2)
            };
        }
    }
}