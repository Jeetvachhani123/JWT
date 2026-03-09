using JWT.Application.DTOs.Auth;
using JWT.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace JWT.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _auth;
        public AuthController(AuthService auth)
        {
            _auth = auth;
        }
        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            try
            {
                var token = _auth.Login(dto);
                return Ok(new { token, message = "Login successful" });
            }
            catch (Exception ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }
        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            try
            {
                _auth.Register(dto);
                return Ok(new { message = "User registered successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}