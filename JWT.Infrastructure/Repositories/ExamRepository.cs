using JWT.Application.Interfaces;
using JWT.Domain.Entities;
using JWT.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace JWT.Infrastructure.Repositories
{
    public class ExamRepository : IExamRepository
    {
        private readonly AppDbContext _context;
        public ExamRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Add(Exam exam)
        {
            _context.Exams.Add(exam);
        }
        public void Update(Exam exam)
        {
            _context.Exams.Update(exam);
        }
        public void Delete(int examId)
        {
            var exam = GetById(examId);
            if (exam != null)
            {
                _context.Exams.Remove(exam);
            }
        }
        public Exam? GetById(int id)
        {
            return _context.Exams
                .Include(e => e.Subject)
                .Include(e => e.Class)
                .FirstOrDefault(e => e.Id == id);
        }
        public IEnumerable<Exam> GetAll()
        {
            return _context.Exams
                .Include(e => e.Subject)
                .Include(e => e.Class)
                .ToList();
        }
        public IEnumerable<Exam> GetActiveExams()
        {
            return _context.Exams
                .Include(e => e.Subject)
                .Include(e => e.Class)
                .Where(e => e.IsActive)
                .ToList();
        }
        public bool Save()
        {
            return _context.SaveChanges() > 0;
        }
    }
}