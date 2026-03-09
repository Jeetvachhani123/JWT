using JWT.Application.DTOs.Exam;
using JWT.Application.DTOs.Results;
using JWT.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JWT.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExamController : ControllerBase
    {
        private readonly IExamService _examService;
        private readonly IResultService _resultService;
        public ExamController(IExamService examService, IResultService resultService)
        {
            _examService = examService;
            _resultService = resultService;
        }
        [Authorize]
        [HttpGet("all")]
        public IActionResult GetAllExams()
        {
            try
            {
                var exams = _examService.GetAllExams();
                return Ok(exams);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [Authorize(Roles ="Admin")]
        [HttpGet("active")]
        public IActionResult GetActiveExams()
        {
            try
            {
                var exams = _examService.GetActiveExams();
                return Ok(exams);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [Authorize(Roles = "Student")]
        [HttpGet("my-results")]
        public IActionResult GetMyResults()
        {
            try
            {
                var studentId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var results = _resultService.GetStudentResults(studentId);
                return Ok(results);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [Authorize(Roles = "Admin,Teacher")]
        [HttpPost("create")]
        public IActionResult CreateExam(CreateExamDto dto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                _examService.CreateExam(dto, userId);
                return Ok(new { message = "Exam created successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [Authorize(Roles = "Student")]
        [HttpPost("submit-result")]
        public IActionResult SubmitResult(SubmitResultDto dto)
        {
            try
            {
                var studentId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                _resultService.SubmitResult(dto, studentId);
                return Ok(new { message = "Result submitted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpGet("{id}")]
        public IActionResult GetExam(int id)
        {
            try
            {
                var exam = _examService.GetExamById(id);
                return Ok(exam);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public IActionResult UpdateExam(int id, CreateExamDto dto)
        {
            try
            {
                _examService.UpdateExam(id, dto);
                return Ok(new { message = "Exam updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public IActionResult DeleteExam(int id)
        {
            try
            {
                _examService.DeleteExam(id);
                return Ok(new { message = "Exam deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("results/{examId}")]
        public IActionResult GetExamResults(int examId)
        {
            try
            {
                var results = _resultService.GetExamResults(examId);
                return Ok(results);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}