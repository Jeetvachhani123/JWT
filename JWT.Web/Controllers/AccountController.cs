using JWT.Web.Models;
using JWT.Web.Models.Auth;
using JWT.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace JWT.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApiService _api;
        private readonly CurrentUserService _currentUser;
        public AccountController(ApiService api, CurrentUserService currentUser)
        {
            _api = api;
            _currentUser = currentUser;
        }
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            var user = _currentUser.GetCurrentUser();
            if (user.IsAuthenticated)
            {
                return RedirectToRoleDashboard(user);
            }
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
                return View(model);
            var result = await _api.LoginAsync(model);
            if (!result.Succeeded || string.IsNullOrWhiteSpace(result.Data))
            {
                ModelState.AddModelError(string.Empty, result.Message ?? "Login failed.");
                return View(model);
            }
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(result.Data);
                var claims = jwt.Claims
                    .Select(c => new Claim(c.Type, c.Value))
                    .ToList();
                var identity = new ClaimsIdentity(
                    claims,
                    CookieAuthenticationDefaults.AuthenticationScheme
                );
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(identity),
                    new AuthenticationProperties
                    {
                        IsPersistent = true,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddHours(2)
                    });
            }
            catch
            {
                _api.ClearToken();
                ModelState.AddModelError(string.Empty, "Failed to process login token.");
                return View(model);
            }
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            var currentUser = _currentUser.GetCurrentUser();
            return RedirectToRoleDashboard(currentUser);
        }
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            if (_currentUser.GetCurrentUser().IsAuthenticated)
            {
                return RedirectToRoleDashboard(_currentUser.GetCurrentUser());
            }
            return View(new RegisterViewModel());
        }
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            var result = await _api.RegisterAsync(model);
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, result.Message ?? "Registration failed.");
                return View(model);
            }
            TempData["Success"] = "Registration successful. Please login.";
            return RedirectToAction(nameof(Login));
        }
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            _api.ClearToken();
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
        private IActionResult RedirectToRoleDashboard(CurrentUser user)
        {
            return user.Role switch
            {
                "Admin" => RedirectToAction("Dashboard", "Admin"),
                "Teacher" => RedirectToAction("Dashboard", "Teacher"),
                "Student" => RedirectToAction("Dashboard", "Student"),
                _ => RedirectToAction("Index", "Home")
            };
        }
    }
}