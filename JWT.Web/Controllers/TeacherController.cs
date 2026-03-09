using JWT.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
namespace JWT.Web.Controllers
{
    [Authorize(Roles = "Teacher")]
    public class TeacherController : Controller
    {
        private readonly ApiService _apiService;
        private readonly CurrentUserService _currentUserService;
        public TeacherController(ApiService apiService, CurrentUserService currentUserService)
        {
            _apiService = apiService;
            _currentUserService = currentUserService;
        }
        public async Task<IActionResult> Dashboard()
        {
            ViewBag.CurrentUser = _currentUserService.GetCurrentUser();
            var result = await _apiService.GetTeacherDashboardAsync();
            if (!result.Succeeded || result.Data == null)
            {
                ViewBag.Dashboard = null;
            }
            else
            {
                ViewBag.Dashboard = result.Data;
            }
            return View();
        }
        public async Task<IActionResult> Exams()
        {
            ViewBag.CurrentUser = _currentUserService.GetCurrentUser();
            var myExamsResult = await _apiService.GetMyExamsAsync();
            var assignedExamsResult = await _apiService.GetAssignedExamsAsync();
            ViewBag.MyExams = myExamsResult.Succeeded && myExamsResult.Data != null
                ? myExamsResult.Data.ToObject<List<object>>()!
                : new List<object>();
            ViewBag.AssignedExams = assignedExamsResult.Succeeded && assignedExamsResult.Data != null
                ? assignedExamsResult.Data.ToObject<List<object>>()!
                : new List<object>();
            if (!myExamsResult.Succeeded)
                TempData["Error"] = myExamsResult.Message ?? "Unable to load exams.";
            return View();
        }
        public async Task<IActionResult> Questions()
        {
            ViewBag.CurrentUser = _currentUserService.GetCurrentUser();
            var result = await _apiService.GetMyQuestionsAsync();
            if (!result.Succeeded || result.Data == null)
            {
                TempData["Error"] = result.Message ?? "Unable to load questions.";
                ViewBag.Questions = new List<object>();
            }
            else
            {
                ViewBag.Questions = result.Data;
            }
            return View();
        }
        public async Task<IActionResult> Results(int? classId)
        {
            ViewBag.CurrentUser = _currentUserService.GetCurrentUser();
            ViewBag.SelectedClassId = classId;
            var classesResult = await _apiService.GetAssignedClassesAsync();
            ViewBag.Classes = classesResult.Succeeded && classesResult.Data != null
                ? classesResult.Data
                : new JArray();
            if (!classId.HasValue)
            {
                ViewBag.ClassResults = new JArray();
                return View();
            }
            var result = await _apiService.GetClassResultsAsync(classId.Value);
            ViewBag.ClassResults = result.Succeeded && result.Data != null
                ? result.Data
                : new JArray();
            return View();
        }
    }
}