using JWT.Web.Models;
using JWT.Web.Models.Exams;
using JWT.Web.Models.Results;
using JWT.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace JWT.Web.Controllers
{
    public class ExamsController : Controller
    {
        private readonly ApiService _api;
        private readonly CurrentUserService _currentUserService;
        public ExamsController(ApiService api, CurrentUserService currentUserService)
        {
            _api = api;
            _currentUserService = currentUserService;
        }
        public async Task<IActionResult> Active()
        {
            var guard = RequireAdmin(nameof(Active));
            if (guard != null) return guard;
            var result = await _api.GetActiveExamsAsync();
            ViewBag.CurrentUser = _currentUserService.GetCurrentUser();
            if (!result.Succeeded)
                TempData["Error"] = result.Message ?? "Unable to load active exams.";
            return View("Index", result.Data ?? new List<ExamViewModel>());
        }
        public async Task<IActionResult> Index()
        {
            var guard = RequireLogin(nameof(Index));
            if (guard != null) return guard;
            var result = await _api.GetAllExamsAsync();
            ViewBag.CurrentUser = _currentUserService.GetCurrentUser();
            if (!result.Succeeded)
                TempData["Error"] = result.Message ?? "Unable to load exams.";
            return View(result.Data ?? new List<ExamViewModel>());
        }
        public async Task<IActionResult> Details(int id)
        {
            var guard = RequireLogin(nameof(Details), new { id });
            if (guard != null) return guard;
            var examResult = await _api.GetExamByIdAsync(id);
            var user = _currentUserService.GetCurrentUser();
            if (!examResult.Succeeded || examResult.Data == null)
            {
                TempData["Error"] = examResult.Message ?? "Exam not found.";
                return RedirectToAction(nameof(Index));
            }
            var vm = new ExamDetailsViewModel
            {
                Exam = examResult.Data,
                CurrentUser = user,
                Submission = new SubmitResultViewModel
                {
                    ExamId = id
                }
            };
            return View(vm);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var guard = RequireAdminOrTeacher(nameof(Create));
            if (guard != null) return guard;
            var user = _currentUserService.GetCurrentUser();
            Newtonsoft.Json.Linq.JArray subjects;
            Newtonsoft.Json.Linq.JArray classes;
            if (user.IsTeacher)
            {
                var subjectsResult = await _api.GetAssignedSubjectsAsync();
                var classesResult = await _api.GetAssignedClassesAsync();
                subjects = subjectsResult.Data != null ? subjectsResult.Data : new Newtonsoft.Json.Linq.JArray();
                classes = classesResult.Data != null ? classesResult.Data : new Newtonsoft.Json.Linq.JArray();
            }
            else
            {
                var subjectsResult = await _api.GetAllSubjectsAsync();
                var classesResult = await _api.GetAllClassesAsync();
                subjects = subjectsResult.Data != null ? subjectsResult.Data : new Newtonsoft.Json.Linq.JArray();
                classes = classesResult.Data != null ? classesResult.Data : new Newtonsoft.Json.Linq.JArray();
            }
            ViewBag.Subjects = subjects;
            ViewBag.Classes = classes;
            return View(new CreateExamViewModel());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateExamViewModel model)
        {
            var guard = RequireAdminOrTeacher(nameof(Create));
            if (guard != null) return guard;
            if (!ModelState.IsValid)
            {
                var user = _currentUserService.GetCurrentUser();
                Newtonsoft.Json.Linq.JArray subjects;
                Newtonsoft.Json.Linq.JArray classes;
                if (user.IsTeacher)
                {
                    var subjectsResult = await _api.GetAssignedSubjectsAsync();
                    var classesResult = await _api.GetAssignedClassesAsync();
                    subjects = subjectsResult.Data != null ? subjectsResult.Data : new Newtonsoft.Json.Linq.JArray();
                    classes = classesResult.Data != null ? classesResult.Data : new Newtonsoft.Json.Linq.JArray();
                }
                else
                {
                    var subjectsResult = await _api.GetAllSubjectsAsync();
                    var classesResult = await _api.GetAllClassesAsync();
                    subjects = subjectsResult.Data != null ? subjectsResult.Data : new Newtonsoft.Json.Linq.JArray();
                    classes = classesResult.Data != null ? classesResult.Data : new Newtonsoft.Json.Linq.JArray();
                }
                ViewBag.Subjects = subjects;
                ViewBag.Classes = classes;
                return View(model);
            }
            var result = await _api.CreateExamAsync(model);
            if (!result.Succeeded)
            {
                var user = _currentUserService.GetCurrentUser();
                Newtonsoft.Json.Linq.JArray subjects;
                Newtonsoft.Json.Linq.JArray classes;
                if (user.IsTeacher)
                {
                    var subjectsResult = await _api.GetAssignedSubjectsAsync();
                    var classesResult = await _api.GetAssignedClassesAsync();
                    subjects = subjectsResult.Data != null ? subjectsResult.Data : new Newtonsoft.Json.Linq.JArray();
                    classes = classesResult.Data != null ? classesResult.Data : new Newtonsoft.Json.Linq.JArray();
                }
                else
                {
                    var subjectsResult = await _api.GetAllSubjectsAsync();
                    var classesResult = await _api.GetAllClassesAsync();
                    subjects = subjectsResult.Data != null ? subjectsResult.Data : new Newtonsoft.Json.Linq.JArray();
                    classes = classesResult.Data != null ? classesResult.Data : new Newtonsoft.Json.Linq.JArray();
                }
                ViewBag.Subjects = subjects;
                ViewBag.Classes = classes;
                ModelState.AddModelError(string.Empty, result.Message ?? "Failed to create exam.");
                return View(model);
            }
            TempData["Success"] = "Exam created successfully.";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var guard = RequireAdminOrTeacher(nameof(Edit), new { id });
            if (guard != null) return guard;
            var result = await _api.GetExamByIdAsync(id);
            if (!result.Succeeded || result.Data == null)
            {
                TempData["Error"] = "Exam not found.";
                return RedirectToAction(nameof(Index));
            }
            var user = _currentUserService.GetCurrentUser();
            Newtonsoft.Json.Linq.JArray subjects;
            Newtonsoft.Json.Linq.JArray classes;
            if (user.IsTeacher)
            {
                var subjectsResult = await _api.GetAssignedSubjectsAsync();
                var classesResult = await _api.GetAssignedClassesAsync();
                subjects = subjectsResult.Data != null ? subjectsResult.Data : new Newtonsoft.Json.Linq.JArray();
                classes = classesResult.Data != null ? classesResult.Data : new Newtonsoft.Json.Linq.JArray();
            }
            else
            {
                var subjectsResult = await _api.GetAllSubjectsAsync();
                var classesResult = await _api.GetAllClassesAsync();
                subjects = subjectsResult.Data != null ? subjectsResult.Data : new Newtonsoft.Json.Linq.JArray();
                classes = classesResult.Data != null ? classesResult.Data : new Newtonsoft.Json.Linq.JArray();
            }
            ViewBag.Subjects = subjects;
            ViewBag.Classes = classes;
            ViewBag.ExamId = id;
            return View(new CreateExamViewModel
            {
                Title = result.Data.Title,
                Description = result.Data.Description,
                TotalQuestions = result.Data.TotalQuestions,
                TotalMarks = result.Data.TotalMarks,
                PassingMarks = result.Data.PassingMarks,
                StartTime = result.Data.StartTime,
                EndTime = result.Data.EndTime,
                DurationInMinutes = result.Data.DurationInMinutes,
                SubjectId = result.Data.SubjectId,
                ClassId = result.Data.ClassId
            });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CreateExamViewModel model)
        {
            var guard = RequireAdminOrTeacher(nameof(Edit), new { id });
            if (guard != null) return guard;
            if (!ModelState.IsValid)
            {
                var user = _currentUserService.GetCurrentUser();
                Newtonsoft.Json.Linq.JArray subjects;
                Newtonsoft.Json.Linq.JArray classes;
                if (user.IsTeacher)
                {
                    var subjectsResult = await _api.GetAssignedSubjectsAsync();
                    var classesResult = await _api.GetAssignedClassesAsync();
                    subjects = subjectsResult.Data != null ? subjectsResult.Data : new Newtonsoft.Json.Linq.JArray();
                    classes = classesResult.Data != null ? classesResult.Data : new Newtonsoft.Json.Linq.JArray();
                }
                else
                {
                    var subjectsResult = await _api.GetAllSubjectsAsync();
                    var classesResult = await _api.GetAllClassesAsync();
                    subjects = subjectsResult.Data != null ? subjectsResult.Data : new Newtonsoft.Json.Linq.JArray();
                    classes = classesResult.Data != null ? classesResult.Data : new Newtonsoft.Json.Linq.JArray();
                }
                ViewBag.Subjects = subjects;
                ViewBag.Classes = classes;
                ViewBag.ExamId = id;
                return View(model);
            }
            var result = await _api.UpdateExamAsync(id, model);
            if (!result.Succeeded)
            {
                var user = _currentUserService.GetCurrentUser();
                Newtonsoft.Json.Linq.JArray subjects;
                Newtonsoft.Json.Linq.JArray classes;
                if (user.IsTeacher)
                {
                    var subjectsResult = await _api.GetAssignedSubjectsAsync();
                    var classesResult = await _api.GetAssignedClassesAsync();
                    subjects = subjectsResult.Data != null ? subjectsResult.Data : new Newtonsoft.Json.Linq.JArray();
                    classes = classesResult.Data != null ? classesResult.Data : new Newtonsoft.Json.Linq.JArray();
                }
                else
                {
                    var subjectsResult = await _api.GetAllSubjectsAsync();
                    var classesResult = await _api.GetAllClassesAsync();
                    subjects = subjectsResult.Data != null ? subjectsResult.Data : new Newtonsoft.Json.Linq.JArray();
                    classes = classesResult.Data != null ? classesResult.Data : new Newtonsoft.Json.Linq.JArray();
                }
                ViewBag.Subjects = subjects;
                ViewBag.Classes = classes;
                ViewBag.ExamId = id;
                ModelState.AddModelError(string.Empty, result.Message ?? "Failed to update exam.");
                return View(model);
            }
            TempData["Success"] = "Exam updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var guard = RequireAdmin(nameof(Index));
            if (guard != null) return guard;
            var result = await _api.DeleteExamAsync(id);
            if (!result.Succeeded)
                TempData["Error"] = result.Message ?? "Failed to delete exam.";
            else
                TempData["Success"] = "Exam deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitResult(ExamDetailsViewModel model)
        {
            if (model.Submission == null)
            {
                TempData["Error"] = "Invalid submission.";
                return RedirectToAction(nameof(Index));
            }
            var guard = RequireStudent(nameof(Details), new { id = model.Submission.ExamId });
            if (guard != null) return guard;
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please provide marks.";
                return RedirectToAction(nameof(Details), new { id = model.Submission.ExamId });
            }
            var result = await _api.SubmitResultAsync(model.Submission);
            if (!result.Succeeded)
                TempData["Error"] = result.Message ?? "Failed to submit result.";
            else
                TempData["Success"] = "Result submitted successfully.";
            return RedirectToAction(nameof(MyResults));
        }
        public async Task<IActionResult> MyResults()
        {
            var guard = RequireStudent(nameof(MyResults));
            if (guard != null) return guard;
            var result = await _api.GetMyResultsAsync();
            if (!result.Succeeded)
                TempData["Error"] = result.Message ?? "Unable to load results.";
            return View(result.Data ?? new List<ResultViewModel>());
        }
        public async Task<IActionResult> ExamResults(int examId)
        {
            var guard = RequireAdmin(nameof(ExamResults), new { examId });
            if (guard != null) return guard;
            var result = await _api.GetExamResultsAsync(examId);
            if (!result.Succeeded)
                TempData["Error"] = result.Message ?? "Unable to load exam results.";
            ViewBag.ExamId = examId;
            return View(result.Data ?? new List<ResultViewModel>());
        }
        private IActionResult? RequireLogin(string action, object? routeValues = null)
        {
            if (_currentUserService.GetCurrentUser().IsAuthenticated)
                return null;
            return RedirectToAction("Login", "Account",
                new { returnUrl = Url.Action(action, routeValues) });
        }
        private IActionResult? RequireAdmin(string action, object? routeValues = null)
        {
            var user = _currentUserService.GetCurrentUser();
            if (user.IsAuthenticated && user.IsAdmin)
                return null;
            TempData["Error"] = "Admin access required.";
            return RedirectToAction("Login", "Account",
                new { returnUrl = Url.Action(action, routeValues) });
        }
        private IActionResult? RequireStudent(string action, object? routeValues = null)
        {
            var user = _currentUserService.GetCurrentUser();
            if (user.IsAuthenticated && user.IsStudent)
                return null;
            TempData["Error"] = "Student access required.";
            return RedirectToAction("Login", "Account",
                new { returnUrl = Url.Action(action, routeValues) });
        }
        private IActionResult? RequireAdminOrTeacher(string action, object? routeValues = null)
        {
            var user = _currentUserService.GetCurrentUser();
            if (user.IsAuthenticated && (user.IsAdmin || user.IsTeacher))
                return null;
            TempData["Error"] = "Admin or Teacher access required.";
            return RedirectToAction("Login", "Account",
                new { returnUrl = Url.Action(action, routeValues) });
        }
    }
    public class ExamDetailsViewModel
    {
        public ExamViewModel? Exam { get; set; }
        public CurrentUser? CurrentUser { get; set; }
        public SubmitResultViewModel? Submission { get; set; }
    }
}