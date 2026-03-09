using JWT.Domain.Entities;

namespace JWT.Application.Interfaces
{
    public interface IUserRepository
    {
        void Add(User user);
        void Update(User user);
        void Delete(int userId);
        User? GetById(int id);
        User? GetByEmail(string email);
        IEnumerable<User> GetAll();
        bool Save();
    }
}