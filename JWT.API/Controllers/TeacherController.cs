using JWT.Application.DTOs.Teacher;
using JWT.Application.Interfaces;
using JWT.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
namespace JWT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Teacher")]
    public class TeacherController : ControllerBase
    {
        private readonly ITeacherService _teacherService;
        private readonly ILogger<TeacherController> _logger;
        public TeacherController(ITeacherService teacherService, ILogger<TeacherController> logger)
        {
            _teacherService = teacherService;
            _logger = logger;
        }
        private int GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            return userIdClaim != null ? int.Parse(userIdClaim.Value) : 0;
        }
        [HttpGet("dashboard")]
        public IActionResult GetDashboard()
        {
            try
            {
                int userId = GetUserId();
                var dashboard = _teacherService.GetDashboard(userId);
                return Ok(dashboard);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dashboard");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpPost("questions/create")]
        public IActionResult CreateQuestion([FromBody] CreateQuestionDto dto)
        {
            try
            {
                int userId = GetUserId();
                _teacherService.CreateQuestion(dto, userId);
                return Ok(new { message = "Question created successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating question");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("questions/by-subject/{subjectId}")]
        public IActionResult GetQuestionsBySubject(int subjectId)
        {
            try
            {
                var questions = _teacherService.GetQuestionsBySubject(subjectId);
                return Ok(questions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting questions");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("questions/my")]
        public IActionResult GetMyQuestions()
        {
            try
            {
                int userId = GetUserId();
                var questions = _teacherService.GetMyQuestions(userId);
                return Ok(questions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting my questions");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpDelete("questions/{id}")]
        public IActionResult DeleteQuestion(int id)
        {
            try
            {
                int userId = GetUserId();
                _teacherService.DeleteQuestion(id, userId);
                return Ok(new { message = "Question deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting question");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpPost("exams/create")]
        public IActionResult CreateExam([FromBody] CreateTeacherExamDto dto)
        {
            try
            {
                int userId = GetUserId();
                _teacherService.CreateExam(dto, userId);
                return Ok(new { message = "Exam created successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating exam");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("exams/my")]
        public IActionResult GetMyExams()
        {
            try
            {
                int userId = GetUserId();
                var exams = _teacherService.GetMyExams(userId);
                return Ok(exams);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting my exams");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("exams/assigned")]
        public IActionResult GetAssignedExams()
        {
            try
            {
                int userId = GetUserId();
                var exams = _teacherService.GetAssignedExams(userId);
                return Ok(exams);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting assigned exams");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpPut("exams/{id}/publish")]
        public IActionResult PublishExam(int id)
        {
            try
            {
                int userId = GetUserId();
                _teacherService.PublishExam(id, userId);
                return Ok(new { message = "Exam published successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error publishing exam");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("results/exam/{examId}")]
        public IActionResult GetExamResults(int examId)
        {
            try
            {
                int userId = GetUserId();
                var results = _teacherService.GetExamResults(examId, userId);
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting exam results");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("results/class/{classId}")]
        public IActionResult GetClassResults(int classId)
        {
            try
            {
                int userId = GetUserId();
                var results = _teacherService.GetClassResults(classId, userId);
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting class results");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpPut("results/{id}/marks")]
        public IActionResult UpdateStudentMarks(int id, [FromBody] int marks)
        {
            try
            {
                int userId = GetUserId();
                _teacherService.UpdateStudentMarks(id, marks, userId);
                return Ok(new { message = "Marks updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating marks");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("classes/assigned")]
        public IActionResult GetAssignedClasses()
        {
            try
            {
                int userId = GetUserId();
                var classes = _teacherService.GetAssignedClasses(userId);
                return Ok(classes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting assigned classes");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("subjects/assigned")]
        public IActionResult GetAssignedSubjects()
        {
            try
            {
                int userId = GetUserId();
                var subjects = _teacherService.GetAssignedSubjects(userId);
                return Ok(subjects);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting assigned subjects");
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}