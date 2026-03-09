using JWT.Domain.Entities;

namespace JWT.Application.Interfaces
{
    public interface IResultRepository
    {
        void Add(Result result);
        void Update(Result result);
        void Delete(int resultId);
        Result? GetById(int id);
        IEnumerable<Result> GetByUserId(int userId);
        IEnumerable<Result> GetByExamId(int examId);
        IEnumerable<Result> GetAll();
        bool Save();
    }
}