using JWT.Web.Models;
using JWT.Web.Models.Questions;
using JWT.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JWT.Web.Controllers
{
    [Authorize(Roles = "Teacher")]
    public class QuestionController : Controller
    {
        private readonly ApiService _apiService;
        public QuestionController(ApiService apiService)
        {
            _apiService = apiService;
        }
        public async Task<IActionResult> Index()
        {
            var response = await _apiService.GetAllQuestionsAsync();
            if (!response.Succeeded)
            {
                ViewBag.Error = response.Message;
                return View(new List<QuestionViewModel>());
            }
            return View(response.Data);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateQuestionViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            var response = await _apiService.CreateQuestionAsync(model);
            if (!response.Succeeded)
            {
                ViewBag.Error = response.Message;
                return View(model);
            }
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Edit(int id)
        {
            var response = await _apiService.GetQuestionByIdAsync(id);
            if (!response.Succeeded || response.Data == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(response.Data);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, QuestionViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            var response = await _apiService.UpdateQuestionAsync(id, model);
            if (!response.Succeeded)
            {
                ViewBag.Error = response.Message;
                return View(model);
            }
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int id)
        {
            await _apiService.DeleteQuestionAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}