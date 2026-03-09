using JWT.Application.DTOs.Auth;
using JWT.Application.Interfaces;
using JWT.Domain.Entities;
using JWT.Domain.Enums;

namespace JWT.Application.Services
{
    public class AuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IJwtService _jwt;
        public AuthService(IUserRepository userRepo, IJwtService jwt)
        {
            _userRepo = userRepo;
            _jwt = jwt;
        }
        public string Login(LoginDto dto)
        {
            var user = _userRepo.GetByEmail(dto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                throw new Exception("Invalid credentials");
            return _jwt.GenerateToken(user);
        }
        public void Register(RegisterDto dto)
        {
            var exists = _userRepo.GetByEmail(dto.Email);
            if (exists != null)
                throw new Exception("User already exists");
            if (!Enum.TryParse<UserRole>(dto.Role, true, out var role))
                throw new Exception("Invalid role");
            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Role = role,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
            _userRepo.Add(user);
            _userRepo.Save();
        }
    }
}