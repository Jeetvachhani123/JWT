using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using JWT.Web.Models;

namespace JWT.Web.Services;
public class CurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }
    public CurrentUser GetCurrentUser()
    {
        var token = _httpContextAccessor.HttpContext?.Session.GetString(ApiService.TokenSessionKey);
        if (string.IsNullOrWhiteSpace(token))
        {
            return CurrentUser.Guest;
        }
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);
            string? Claim(string type) => jwt.Claims.FirstOrDefault(c =>
                string.Equals(c.Type, type, StringComparison.OrdinalIgnoreCase))?.Value;
            var role = Claim(ClaimTypes.Role) ?? Claim("role");
            var nameId = Claim(ClaimTypes.NameIdentifier) ?? Claim(JwtRegisteredClaimNames.Sub);
            var email = Claim(JwtRegisteredClaimNames.Email) ?? Claim(ClaimTypes.Email);
            var fullName = Claim("FullName") ?? Claim(ClaimTypes.Name);
            return new CurrentUser
            {
                IsAuthenticated = true,
                Role = role,
                UserId = nameId,
                Email = email,
                FullName = fullName,
                Token = token
            };
        }
        catch
        {
            return CurrentUser.Guest;
        }
    }
}