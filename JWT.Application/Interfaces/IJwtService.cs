using JWT.Domain.Entities;

namespace JWT.Application.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}