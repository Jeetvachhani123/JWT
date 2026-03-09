using JWT.Application.DTOs.Teacher;
using JWT.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JWT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Teacher")]
    public class QuestionController : ControllerBase
    {
        private readonly ITeacherService _teacherService;
        private readonly ILogger<QuestionController> _logger;
        public QuestionController(
            ITeacherService teacherService,
            ILogger<QuestionController> logger)
        {
            _teacherService = teacherService;
            _logger = logger;
        }
        private int GetUserId()
        {
            return int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0"
            );
        }
        [HttpPost("create")]
        public IActionResult CreateQuestion([FromBody] CreateQuestionDto dto)
        {
            try
            {
                int teacherId = GetUserId();
                _teacherService.CreateQuestion(dto, teacherId);
                return Ok(new { message = "Question created successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating question");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("subject/{subjectId}")]
        public IActionResult GetQuestionsBySubject(int subjectId)
        {
            try
            {
                var questions = _teacherService.GetQuestionsBySubject(subjectId);
                return Ok(questions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting questions by subject");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("my")]
        public IActionResult GetMyQuestions()
        {
            try
            {
                int teacherId = GetUserId();
                var questions = _teacherService.GetMyQuestions(teacherId);
                return Ok(questions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting my questions");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteQuestion(int id)
        {
            try
            {
                int teacherId = GetUserId();
                _teacherService.DeleteQuestion(id, teacherId);
                return Ok(new { message = "Question deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting question");
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}