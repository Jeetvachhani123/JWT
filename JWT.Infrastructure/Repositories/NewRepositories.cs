using JWT.Application.Interfaces;
using JWT.Domain.Entities;
using JWT.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace JWT.Infrastructure.Repositories
{
    public class SubjectRepository : ISubjectRepository
    {
        private readonly AppDbContext _context;
        public SubjectRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Add(Subject subject)
        {
            _context.Subjects.Add(subject);
        }
        public void Update(Subject subject)
        {
            _context.Subjects.Update(subject);
        }
        public void Delete(int id)
        {
            var subject = GetById(id);
            if (subject != null)
                _context.Subjects.Remove(subject);
        }
        public Subject? GetById(int id)
        {
            return _context.Subjects
                .Include(s => s.Exams)
                .Include(s => s.Questions)
                .FirstOrDefault(s => s.Id == id);
        }
        public List<Subject> GetAll()
        {
            return _context.Subjects
                .Include(s => s.Exams)
                .Include(s => s.Questions)
                .ToList();
        }
        public bool Save()
        {
            return _context.SaveChanges() > 0;
        }
    }
    public class ClassRepository : IClassRepository
    {
        private readonly AppDbContext _context;
        public ClassRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Add(Class classEntity)
        {
            _context.Classes.Add(classEntity);
        }
        public void Update(Class classEntity)
        {
            _context.Classes.Update(classEntity);
        }
        public void Delete(int id)
        {
            var classEntity = GetById(id);
            if (classEntity != null)
                _context.Classes.Remove(classEntity);
        }
        public Class? GetById(int id)
        {
            return _context.Classes
                .Include(c => c.ClassTeacher)
                .Include(c => c.StudentClasses)
                .Include(c => c.Exams)
                .FirstOrDefault(c => c.Id == id);
        }
        public List<Class> GetAll()
        {
            return _context.Classes
                .Include(c => c.ClassTeacher)
                .Include(c => c.StudentClasses)
                .Include(c => c.Exams)
                .ToList();
        }
        public bool Save()
        {
            return _context.SaveChanges() > 0;
        }
    }
    public class QuestionRepository : IQuestionRepository
    {
        private readonly AppDbContext _context;
        public QuestionRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Add(Question question)
        {
            _context.Questions.Add(question);
        }
        public void Update(Question question)
        {
            _context.Questions.Update(question);
        }
        public void Delete(int id)
        {
            var question = GetById(id);
            if (question != null)
                _context.Questions.Remove(question);
        }
        public Question? GetById(int id)
        {
            return _context.Questions
                .Include(q => q.Subject)
                .Include(q => q.CreatedByUser)
                .Include(q => q.ExamQuestions)
                .FirstOrDefault(q => q.Id == id);
        }
        public List<Question> GetBySubjectId(int subjectId)
        {
            return _context.Questions
                .Where(q => q.SubjectId == subjectId)
                .Include(q => q.Subject)
                .Include(q => q.CreatedByUser)
                .ToList();
        }
        public List<Question> GetByCreatedUserId(int userId)
        {
            return _context.Questions
                .Where(q => q.CreatedByUserId == userId)
                .Include(q => q.Subject)
                .Include(q => q.CreatedByUser)
                .ToList();
        }
        public List<Question> GetAll()
        {
            return _context.Questions
                .Include(q => q.Subject)
                .Include(q => q.CreatedByUser)
                .ToList();
        }
        public bool Save()
        {
            return _context.SaveChanges() > 0;
        }
    }
    public class TeacherSubjectRepository : ITeacherSubjectRepository
    {
        private readonly AppDbContext _context;
        public TeacherSubjectRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Add(TeacherSubject teacherSubject)
        {
            _context.TeacherSubjects.Add(teacherSubject);
        }
        public void Update(TeacherSubject teacherSubject)
        {
            _context.TeacherSubjects.Update(teacherSubject);
        }
        public void Delete(int id)
        {
            var ts = GetById(id);
            if (ts != null)
                _context.TeacherSubjects.Remove(ts);
        }
        public TeacherSubject? GetById(int id)
        {
            return _context.TeacherSubjects
                .Include(ts => ts.Teacher)
                .Include(ts => ts.Subject)
                .Include(ts => ts.Class)
                .FirstOrDefault(ts => ts.Id == id);
        }
        public List<TeacherSubject> GetByTeacherId(int teacherId)
        {
            return _context.TeacherSubjects
                .Where(ts => ts.TeacherId == teacherId)
                .Include(ts => ts.Teacher)
                .Include(ts => ts.Subject)
                .Include(ts => ts.Class)
                    .ThenInclude(c => c.StudentClasses)
                .ToList();
        }
        public List<TeacherSubject> GetByClassId(int classId)
        {
            return _context.TeacherSubjects
                .Where(ts => ts.ClassId == classId)
                .Include(ts => ts.Teacher)
                .Include(ts => ts.Subject)
                .Include(ts => ts.Class)
                .ToList();
        }
        public List<TeacherSubject> GetAll()
        {
            return _context.TeacherSubjects
                .Include(ts => ts.Teacher)
                .Include(ts => ts.Subject)
                .Include(ts => ts.Class)
                .ToList();
        }
        public bool Save()
        {
            return _context.SaveChanges() > 0;
        }
    }
    public class StudentClassRepository : IStudentClassRepository
    {
        private readonly AppDbContext _context;
        public StudentClassRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Add(StudentClass studentClass)
        {
            _context.StudentClasses.Add(studentClass);
        }
        public void Update(StudentClass studentClass)
        {
            _context.StudentClasses.Update(studentClass);
        }
        public void Delete(int id)
        {
            var sc = GetById(id);
            if (sc != null)
                _context.StudentClasses.Remove(sc);
        }
        public StudentClass? GetById(int id)
        {
            return _context.StudentClasses
                .Include(sc => sc.StudentUser)
                .Include(sc => sc.Class)
                .FirstOrDefault(sc => sc.Id == id);
        }
        public List<StudentClass> GetByStudentId(int studentId)
        {
            return _context.StudentClasses
                .Where(sc => sc.StudentUserId == studentId)
                .Include(sc => sc.StudentUser)
                .Include(sc => sc.Class)
                .ToList();
        }
        public List<StudentClass> GetByClassId(int classId)
        {
            return _context.StudentClasses
                .Where(sc => sc.ClassId == classId)
                .Include(sc => sc.StudentUser)
                .Include(sc => sc.Class)
                .ToList();
        }
        public StudentClass? GetByStudentAndClass(int studentId, int classId)
        {
            return _context.StudentClasses
                .FirstOrDefault(sc => sc.StudentUserId == studentId && sc.ClassId == classId);
        }
        public List<StudentClass> GetAll()
        {
            return _context.StudentClasses
                .Include(sc => sc.StudentUser)
                .Include(sc => sc.Class)
                .ToList();
        }
        public bool Save()
        {
            return _context.SaveChanges() > 0;
        }
    }
    public class ExamQuestionRepository : IExamQuestionRepository
    {
        private readonly AppDbContext _context;
        public ExamQuestionRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Add(ExamQuestion examQuestion)
        {
            _context.ExamQuestions.Add(examQuestion);
        }
        public void Update(ExamQuestion examQuestion)
        {
            _context.ExamQuestions.Update(examQuestion);
        }
        public void Delete(int id)
        {
            var eq = GetById(id);
            if (eq != null)
                _context.ExamQuestions.Remove(eq);
        }
        public ExamQuestion? GetById(int id)
        {
            return _context.ExamQuestions
                .Include(eq => eq.Exam)
                .Include(eq => eq.Question)
                .FirstOrDefault(eq => eq.Id == id);
        }
        public List<ExamQuestion> GetByExamId(int examId)
        {
            return _context.ExamQuestions
                .Where(eq => eq.ExamId == examId)
                .Include(eq => eq.Exam)
                .Include(eq => eq.Question)
                .OrderBy(eq => eq.QuestionOrder)
                .ToList();
        }
        public List<ExamQuestion> GetAll()
        {
            return _context.ExamQuestions
                .Include(eq => eq.Exam)
                .Include(eq => eq.Question)
                .ToList();
        }
        public bool Save()
        {
            return _context.SaveChanges() > 0;
        }
    }
    public class StudentAnswerRepository : IStudentAnswerRepository
    {
        private readonly AppDbContext _context;
        public StudentAnswerRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Add(StudentAnswer studentAnswer)
        {
            _context.StudentAnswers.Add(studentAnswer);
        }
        public void AddRange(List<StudentAnswer> answers)
        {
            _context.StudentAnswers.AddRange(answers);
        }
        public void Update(StudentAnswer studentAnswer)
        {
            _context.StudentAnswers.Update(studentAnswer);
        }
        public void Delete(int id)
        {
            var sa = GetById(id);
            if (sa != null)
                _context.StudentAnswers.Remove(sa);
        }
        public StudentAnswer? GetById(int id)
        {
            return _context.StudentAnswers
                .Include(sa => sa.Result)
                .Include(sa => sa.Question)
                .FirstOrDefault(sa => sa.Id == id);
        }
        public List<StudentAnswer> GetByResultId(int resultId)
        {
            return _context.StudentAnswers
                .Where(sa => sa.ResultId == resultId)
                .Include(sa => sa.Result)
                .Include(sa => sa.Question)
                .ToList();
        }
        public List<StudentAnswer> GetAll()
        {
            return _context.StudentAnswers
                .Include(sa => sa.Result)
                .Include(sa => sa.Question)
                .ToList();
        }
        public bool Save()
        {
            return _context.SaveChanges() > 0;
        }
    }
}