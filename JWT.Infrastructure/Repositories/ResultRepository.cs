using JWT.Application.Interfaces;
using JWT.Domain.Entities;
using JWT.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace JWT.Infrastructure.Repositories
{
    public class ResultRepository : IResultRepository
    {
        private readonly AppDbContext _context;
        public ResultRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Add(Result result)
        {
            _context.Results.Add(result);
        }
        public void Update(Result result)
        {
            _context.Results.Update(result);
        }
        public void Delete(int resultId)
        {
            var result = GetById(resultId);
            if (result != null)
            {
                _context.Results.Remove(result);
            }
        }
        public Result? GetById(int id)
        {
            return _context.Results
                .Include(r => r.Exam)
                    .ThenInclude(e => e.Subject)
                .Include(r => r.User)
                .Include(r => r.StudentAnswers)
                    .ThenInclude(sa => sa.Question)
                .FirstOrDefault(r => r.Id == id);
        }
        public IEnumerable<Result> GetByUserId(int userId)
        {
            return _context.Results
                .Where(r => r.UserId == userId)
                .Include(r => r.Exam)
                    .ThenInclude(e => e.Subject)
                .Include(r => r.User)
                .Include(r => r.StudentAnswers)
                .ToList();
        }
        public IEnumerable<Result> GetByExamId(int examId)
        {
            return _context.Results
                .Where(r => r.ExamId == examId)
                .Include(r => r.Exam)
                    .ThenInclude(e => e.Subject)
                .Include(r => r.User)
                .Include(r => r.StudentAnswers)
                    .ThenInclude(sa => sa.Question)
                .ToList();
        }
        public IEnumerable<Result> GetAll()
        {
            return _context.Results
                .Include(r => r.Exam)
                    .ThenInclude(e => e.Subject)
                .Include(r => r.User)
                .Include(r => r.StudentAnswers)
                .ToList();
        }
        public bool Save()
        {
            return _context.SaveChanges() > 0;
        }
    }
}