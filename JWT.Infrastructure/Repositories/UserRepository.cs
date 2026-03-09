using JWT.Application.Interfaces;
using JWT.Domain.Entities;
using JWT.Infrastructure.Persistence;

namespace JWT.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Add(User user)
        {
            _context.Users.Add(user);
        }
        public void Update(User user)
        {
            _context.Users.Update(user);
        }
        public void Delete(int userId)
        {
            var user = GetById(userId);
            if (user != null)
            {
                _context.Users.Remove(user);
            }
        }
        public User? GetById(int id)
        {
            return _context.Users.FirstOrDefault(u => u.Id == id);
        }
        public User? GetByEmail(string email)
        {
            return _context.Users.FirstOrDefault(u => u.Email == email);
        }
        public IEnumerable<User> GetAll()
        {
            return _context.Users.ToList();
        }
        public bool Save()
        {
            return _context.SaveChanges() > 0;
        }
    }
}