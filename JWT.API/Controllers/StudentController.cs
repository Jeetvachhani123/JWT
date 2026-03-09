using JWT.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JWT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Student")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly ILogger<StudentController> _logger;
        public StudentController(IStudentService studentService, ILogger<StudentController> logger)
        {
            _studentService = studentService;
            _logger = logger;
        }
        private int GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            return userIdClaim != null ? int.Parse(userIdClaim.Value) : 0;
        }
        [HttpGet("exams/upcoming")]
        public IActionResult GetUpcomingExams()
        {
            try
            {
                int userId = GetUserId();
                var exams = _studentService.GetUpcomingExams(userId);
                return Ok(exams);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting upcoming exams");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("exams/available")]
        public IActionResult GetAvailableExams()
        {
            try
            {
                int userId = GetUserId();
                var exams = _studentService.GetAvailableExams(userId);
                return Ok(exams);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting available exams");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("exams/{id}/details")]
        public IActionResult GetExamDetails(int id)
        {
            try
            {
                int userId = GetUserId();
                var exam = _studentService.GetExamDetails(id, userId);
                return Ok(exam);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting exam details");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("exams/{id}/can-attempt")]
        public IActionResult CanAttemptExam(int id)
        {
            try
            {
                int userId = GetUserId();
                bool canAttempt = _studentService.CanAttemptExam(id, userId);
                return Ok(new { canAttempt });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking exam attempt");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpPost("exams/{id}/attempt")]
        public IActionResult AttemptExam(int id)
        {
            try
            {
                int userId = GetUserId();
                _studentService.AttemptExam(id, userId);
                return Ok(new { message = "Exam attempt started" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error attempting exam");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("exams/{id}/attempted")]
        public IActionResult IsExamAttempted(int id)
        {
            try
            {
                int userId = GetUserId();
                bool attempted = _studentService.IsExamAlreadyAttempted(id, userId);
                return Ok(new { attempted });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking exam attempt status");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("results/my")]
        public IActionResult GetMyResults()
        {
            try
            {
                int userId = GetUserId();
                var results = _studentService.GetMyResults(userId);
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting my results");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("results/{id}")]
        public IActionResult GetResultDetails(int id)
        {
            try
            {
                int userId = GetUserId();
                var result = _studentService.GetResultDetails(id, userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting result details");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("results/subject/{subjectId}")]
        public IActionResult GetResultsBySubject(int subjectId)
        {
            try
            {
                int userId = GetUserId();
                var results = _studentService.GetResultsBySubject(subjectId, userId);
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting results by subject");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("results/marksheet")]
        public IActionResult GetMarksheet()
        {
            try
            {
                int userId = GetUserId();
                var results = _studentService.GetMyResults(userId);
                return Ok(new
                {
                    student = userId,
                    totalExams = results.Count,
                    totalMarks = results.Sum(r => r.TotalMarks),
                    obtainedMarks = results.Sum(r => r.MarksObtained),
                    averagePercentage = results.Count > 0 ? results.Average(r => r.Percentage) : 0,
                    results = results
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating marksheet");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("dashboard")]
        public IActionResult GetDashboard()
        {
            try
            {
                int userId = GetUserId();
                var dashboard = _studentService.GetDashboard(userId);
                return Ok(dashboard);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dashboard");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("exams/{id}/take")]
        public IActionResult GetExamForTaking(int id)
        {
            try
            {
                int userId = GetUserId();
                var exam = _studentService.GetExamForTaking(id, userId);
                return Ok(exam);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting exam for taking");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpPost("exams/submit")]
        public IActionResult SubmitExam([FromBody] Application.DTOs.Student.SubmitExamDto dto)
        {
            try
            {
                int userId = GetUserId();
                var result = _studentService.SubmitExam(dto, userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting exam");
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}