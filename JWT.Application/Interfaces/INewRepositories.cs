using JWT.Domain.Entities;

namespace JWT.Application.Interfaces
{
    public interface ISubjectRepository
    {
        void Add(Subject subject);
        void Update(Subject subject);
        void Delete(int id);
        Subject? GetById(int id);
        List<Subject> GetAll();
        bool Save();
    }
    public interface IClassRepository
    {
        void Add(Class classEntity);
        void Update(Class classEntity);
        void Delete(int id);
        Class? GetById(int id);
        List<Class> GetAll();
        bool Save();
    }
    public interface IQuestionRepository
    {
        void Add(Question question);
        void Update(Question question);
        void Delete(int id);
        Question? GetById(int id);
        List<Question> GetBySubjectId(int subjectId);
        List<Question> GetByCreatedUserId(int userId);
        List<Question> GetAll();
        bool Save();
    }
    public interface ITeacherSubjectRepository
    {
        void Add(TeacherSubject teacherSubject);
        void Update(TeacherSubject teacherSubject);
        void Delete(int id);
        TeacherSubject? GetById(int id);
        List<TeacherSubject> GetByTeacherId(int teacherId);
        List<TeacherSubject> GetByClassId(int classId);
        List<TeacherSubject> GetAll();
        bool Save();
    }
    public interface IStudentClassRepository
    {
        void Add(StudentClass studentClass);
        void Update(StudentClass studentClass);
        void Delete(int id);
        StudentClass? GetById(int id);
        List<StudentClass> GetByStudentId(int studentId);
        List<StudentClass> GetByClassId(int classId);
        StudentClass? GetByStudentAndClass(int studentId, int classId);
        List<StudentClass> GetAll();
        bool Save();
    }
    public interface IExamQuestionRepository
    {
        void Add(ExamQuestion examQuestion);
        void Update(ExamQuestion examQuestion);
        void Delete(int id);
        ExamQuestion? GetById(int id);
        List<ExamQuestion> GetByExamId(int examId);
        List<ExamQuestion> GetAll();
        bool Save();
    }
    public interface IStudentAnswerRepository
    {
        void Add(StudentAnswer studentAnswer);
        void AddRange(List<StudentAnswer> answers);
        void Update(StudentAnswer studentAnswer);
        void Delete(int id);
        StudentAnswer? GetById(int id);
        List<StudentAnswer> GetByResultId(int resultId);
        List<StudentAnswer> GetAll();
        bool Save();
    }
}