using JWT.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace JWT.Web.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private readonly ApiService _apiService;
        private readonly CurrentUserService _currentUserService;
        public StudentController(ApiService apiService, CurrentUserService currentUserService)
        {
            _apiService = apiService;
            _currentUserService = currentUserService;
        }
        public async Task<IActionResult> Dashboard()
        {
            ViewBag.CurrentUser = _currentUserService.GetCurrentUser();
            var result = await _apiService.GetStudentDashboardAsync();
            if (!result.Succeeded || result.Data == null)
            {
                TempData["Error"] = result.Message ?? "Unable to load dashboard.";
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
            var availableResult = await _apiService.GetAvailableExamsAsync();
            var upcomingResult = await _apiService.GetUpcomingExamsAsync();
            ViewBag.AvailableExams = availableResult.Succeeded && availableResult.Data != null
                ? availableResult.Data
                : new JArray();
            ViewBag.UpcomingExams = upcomingResult.Succeeded && upcomingResult.Data != null
                ? upcomingResult.Data
                : new JArray();
            ViewBag.ErrorMessage = !availableResult.Succeeded
                ? availableResult.Message
                : null;
            return View();
        }
        public async Task<IActionResult> Results(string? tab)
        {
            ViewBag.CurrentUser = _currentUserService.GetCurrentUser();
            var result = await _apiService.GetMyResultsAsync();
            ViewBag.Results = (result.Succeeded && result.Data != null)
                ? JArray.FromObject(result.Data)
                : new JArray();
            ViewBag.ErrorMessage = result.Succeeded ? null : result.Message;
            if (tab == "marksheet")
            {
                var marksheetResult = await _apiService.GetStudentMarksheetAsync();
                ViewBag.Marksheet = marksheetResult.Succeeded ? marksheetResult.Data : null;
            }
            ViewBag.ActiveTab = tab;
            return View();
        }
        public async Task<IActionResult> TakeExam(int id)
        {
            ViewBag.CurrentUser = _currentUserService.GetCurrentUser();
            var result = await _apiService.GetExamForTakingAsync(id);
            if (!result.Succeeded || result.Data == null)
            {
                TempData["Error"] = result.Message ?? "Unable to load exam.";
                return RedirectToAction(nameof(Exams));
            }
            ViewBag.Exam = result.Data;
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitExam(int examId, string answersJson)
        {
            if (string.IsNullOrWhiteSpace(answersJson))
            {
                TempData["Error"] = "Invalid answers submission.";
                return RedirectToAction(nameof(Exams));
            }
            List<AnswerSubmission> answers;
            try
            {
                answers = JsonConvert.DeserializeObject<List<AnswerSubmission>>(answersJson)
                          ?? new List<AnswerSubmission>();
            }
            catch
            {
                TempData["Error"] = "Invalid answer format.";
                return RedirectToAction(nameof(Exams));
            }
            var submitDto = new
            {
                ExamId = examId,
                Answers = answers.Select(a => new
                {
                    QuestionId = a.QuestionId,
                    SelectedOption = a.SelectedOption
                }).ToList()
            };
            var result = await _apiService.SubmitExamAsync(submitDto);
            if (!result.Succeeded || result.Data == null)
            {
                TempData["Error"] = result.Message ?? "Unable to submit exam.";
                return RedirectToAction(nameof(Exams));
            }
            ViewBag.CurrentUser = _currentUserService.GetCurrentUser();
            ViewBag.Result = result.Data;
            return View("ExamResult");
        }
        private class AnswerSubmission
        {
            public int QuestionId { get; set; }
            public char? SelectedOption { get; set; }
        }
    }
}