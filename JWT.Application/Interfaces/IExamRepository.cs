using JWT.Domain.Entities;

namespace JWT.Application.Interfaces
{
    public interface IExamRepository
    {
        void Add(Exam exam);
        void Update(Exam exam);
        void Delete(int examId);
        Exam? GetById(int id);
        IEnumerable<Exam> GetAll();
        IEnumerable<Exam> GetActiveExams();
        bool Save();
    }
}