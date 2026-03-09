using JWT.Web.Models;
using JWT.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JWT.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApiService _apiService;
        private readonly CurrentUserService _currentUserService;
        public AdminController(ApiService apiService, CurrentUserService currentUserService)
        {
            _apiService = apiService;
            _currentUserService = currentUserService;
        }
        public async Task<IActionResult> Dashboard()
        {
            var currentUser = _currentUserService.GetCurrentUser();
            if (!currentUser.IsAuthenticated || currentUser.Role != "Admin")
            {
                return RedirectToAction("AccessDenied", "Account");
            }
            try
            {
                var result = await _apiService.GetAdminDashboardAsync();
                if (!result.Succeeded)
                {
                    HandleApiFailure(result.Message);
                    return View();
                }
                ViewBag.Dashboard = result.Data;
                return View();
            }
            catch
            {
                TempData["Error"] = "Unable to load dashboard.";
                return View();
            }
        }
        public async Task<IActionResult> Classes()
        {
            var currentUser = _currentUserService.GetCurrentUser();
            if (currentUser.Role != "Admin")
            {
                return RedirectToAction("AccessDenied", "Account");
            }
            var classesResult = await _apiService.GetAllClassesAsync();
            var teachersResult = await _apiService.GetTeachersAsync();
            var studentsResult = await _apiService.GetStudentsAsync();
            ViewBag.Classes = classesResult.Succeeded
                ? classesResult.Data
                : null;
            ViewBag.Teachers = teachersResult.Succeeded
                ? teachersResult.Data
                : null;
            ViewBag.Students = studentsResult.Succeeded
                ? studentsResult.Data
                : null;
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignClassTeacher(int classId, int teacherId)
        {
            var result = await _apiService.AssignClassTeacherAsync(classId, teacherId);
            SetTempDataMessage(result);
            return RedirectToAction(nameof(Classes));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EnrollStudent(int classId, int studentId)
        {
            var result = await _apiService.EnrollStudentAsync(classId, studentId);
            SetTempDataMessage(result);
            return RedirectToAction(nameof(Classes));
        }
        public async Task<IActionResult> Subjects()
        {
            var currentUser = _currentUserService.GetCurrentUser();
            if (currentUser.Role != "Admin")
            {
                return RedirectToAction("AccessDenied", "Account");
            }
            var result = await _apiService.GetAllSubjectsAsync();
            if (!result.Succeeded)
            {
                HandleApiFailure(result.Message);
                ViewBag.Subjects = null;
            }
            else
            {
                ViewBag.Subjects = result.Data;
            }
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSubject(int id)
        {
            var result = await _apiService.DeleteSubjectAsync(id);
            SetTempDataMessage(result);
            return RedirectToAction(nameof(Subjects));
        }
        public async Task<IActionResult> Users()
        {
            var currentUser = _currentUserService.GetCurrentUser();
            if (currentUser.Role != "Admin")
            {
                return RedirectToAction("AccessDenied", "Account");
            }
            var result = await _apiService.GetAllUsersAsync();
            if (!result.Succeeded)
            {
                HandleApiFailure(result.Message);
                ViewBag.Users = null;
            }
            else
            {
                ViewBag.Users = result.Data;
            }
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _apiService.DeleteUserAsync(id);
            SetTempDataMessage(result);
            return RedirectToAction(nameof(Users));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(string fullName, string email, string password, int role)
        {
            var dto = new { FullName = fullName, Email = email, Password = password, Role = role };
            var result = await _apiService.CreateUserAsync(dto);
            SetTempDataMessage(result);
            return RedirectToAction(nameof(Users));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateUserRole(int userId, int newRole)
        {
            var result = await _apiService.UpdateUserRoleAsync(userId, newRole);
            SetTempDataMessage(result);
            return RedirectToAction(nameof(Users));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSubject(string name, string code, string description, int credits)
        {
            var dto = new { Name = name, Code = code, Description = description, Credits = credits };
            var result = await _apiService.CreateSubjectAsync(dto);
            SetTempDataMessage(result);
            return RedirectToAction(nameof(Subjects));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateClass(string name, string section, int capacity, int? classTeacherId)
        {
            var dto = new { Name = name, Section = section, Capacity = capacity, ClassTeacherId = classTeacherId };
            var result = await _apiService.CreateClassAsync(dto);
            SetTempDataMessage(result);
            return RedirectToAction(nameof(Classes));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PublishExam(int examId)
        {
            var result = await _apiService.PublishExamAsync(examId);
            SetTempDataMessage(result);
            return RedirectToAction(nameof(Dashboard));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UnpublishExam(int examId)
        {
            var result = await _apiService.UnpublishExamAsync(examId);
            SetTempDataMessage(result);
            return RedirectToAction(nameof(Dashboard));
        }
        private void HandleApiFailure(string? message)
        {
            if (!string.IsNullOrWhiteSpace(message) &&
                message.Contains("Unauthorized", StringComparison.OrdinalIgnoreCase))
            {
                _apiService.ClearToken();
                HttpContext.Session.Clear();
                TempData["Error"] = "Session expired. Please login again.";
            }
            else
            {
                TempData["Error"] = message ?? "Operation failed.";
            }
        }
        private void SetTempDataMessage(ApiResult result)
        {
            if (result.Succeeded)
            {
                TempData["Success"] = result.Message ?? "Operation completed successfully.";
            }
            else
            {
                TempData["Error"] = result.Message ?? "Operation failed.";
            }
        }
    }
}