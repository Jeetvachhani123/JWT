using JWT.Application.DTOs.Admin;
using JWT.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JWT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;
        private readonly ILogger<AdminController> _logger;
        public AdminController(IAdminService adminService, ILogger<AdminController> logger)
        {
            _adminService = adminService;
            _logger = logger;
        }
        [HttpPost("users/create")]
        public IActionResult CreateUser([FromBody] CreateUserDto dto)
        {
            try
            {
                _adminService.CreateUser(dto);
                return Ok(new { message = "User created successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("users/all")]
        public IActionResult GetAllUsers()
        {
            try
            {
                var users = _adminService.GetAllUsers();
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting users");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpDelete("users/{id}")]
        public IActionResult DeleteUser(int id)
        {
            try
            {
                _adminService.DeleteUser(id);
                return Ok(new { message = "User deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpPut("users/{id}/role")]
        public IActionResult UpdateUserRole(int id, [FromBody] int newRole)
        {
            try
            {
                _adminService.UpdateUserRole(id, newRole);
                return Ok(new { message = "User role updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user role");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpPost("subjects/create")]
        public IActionResult CreateSubject([FromBody] CreateSubjectDto dto)
        {
            try
            {
                _adminService.CreateSubject(dto);
                return Ok(new { message = "Subject created successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating subject");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("subjects/all")]
        public IActionResult GetAllSubjects()
        {
            try
            {
                var subjects = _adminService.GetAllSubjects();
                return Ok(subjects);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting subjects");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpDelete("subjects/{id}")]
        public IActionResult DeleteSubject(int id)
        {
            try
            {
                _adminService.DeleteSubject(id);
                return Ok(new { message = "Subject deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting subject");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpPost("classes/create")]
        public IActionResult CreateClass([FromBody] CreateClassDto dto)
        {
            try
            {
                _adminService.CreateClass(dto);
                return Ok(new { message = "Class created successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating class");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("classes/all")]
        public IActionResult GetAllClasses()
        {
            try
            {
                var classes = _adminService.GetAllClasses();
                return Ok(classes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting classes");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpPut("classes/{id}/teacher")]
        public IActionResult AssignClassTeacher(int id, [FromBody] int teacherId)
        {
            try
            {
                _adminService.AssignClassTeacher(id, teacherId);
                return Ok(new { message = "Class teacher assigned successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning class teacher");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("teachers")]
        public IActionResult GetAllTeachers()
        {
            try
            {
                var users = _adminService.GetAllUsers();
                var teachers = new List<object>();
                
                foreach (var user in users)
                {
                    try
                    {
                        var userType = user.GetType();
                        var roleProperty = userType.GetProperty("Role");
                        var idProperty = userType.GetProperty("Id");
                        var nameProperty = userType.GetProperty("FullName");

                        if (roleProperty != null && idProperty != null && nameProperty != null)
                        {
                            var roleValue = roleProperty.GetValue(user);
                            var idValue = idProperty.GetValue(user);
                            var nameValue = nameProperty.GetValue(user);

                            if (roleValue != null && idValue != null && nameValue != null)
                            {
                                string roleStr = roleValue.ToString() ?? "";
                                if (roleStr.Equals("Teacher", StringComparison.OrdinalIgnoreCase) || roleStr == "3")
                                {
                                    teachers.Add(new
                                    {
                                        Id = (int)idValue,
                                        FullName = (string)nameValue
                                    });
                                }
                            }
                        }
                    }
                    catch (Exception itemEx)
                    {
                        _logger.LogWarning(itemEx, "Error processing user object in GetAllTeachers");
                        continue;
                    }
                }
                
                return Ok(teachers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting teachers");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpPost("teachers/assign-subject")]
        public IActionResult AssignTeacherSubject([FromBody] AssignTeacherSubjectDto dto)
        {
            try
            {
                _adminService.AssignTeacherSubject(dto);
                return Ok(new { message = "Teacher assigned to subject successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning teacher to subject");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("teachers/{id}/subjects")]
        public IActionResult GetTeacherSubjects(int id)
        {
            try
            {
                var subjects = _adminService.GetTeacherSubjects(id);
                return Ok(subjects);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting teacher subjects");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpPost("students/enroll")]
        public IActionResult EnrollStudent([FromBody] EnrollStudentDto dto)
        {
            try
            {
                _adminService.EnrollStudent(dto);
                return Ok(new { message = "Student enrolled successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error enrolling student");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("classes/{id}/students")]
        public IActionResult GetStudentsByClass(int id)
        {
            try
            {
                var students = _adminService.GetStudentsByClass(id);
                return Ok(students);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting class students");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("exams/all")]
        public IActionResult GetAllExams()
        {
            try
            {
                var exams = _adminService.GetAllExams();
                return Ok(exams);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting exams");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpPut("exams/{id}/publish")]
        public IActionResult PublishExam(int id)
        {
            try
            {
                _adminService.PublishExam(id);
                return Ok(new { message = "Exam published successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error publishing exam");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpPut("exams/{id}/unpublish")]
        public IActionResult UnpublishExam(int id)
        {
            try
            {
                _adminService.UnpublishExam(id);
                return Ok(new { message = "Exam unpublished successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error unpublishing exam");
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("dashboard")]
        public IActionResult GetDashboard()
        {
            try
            {
                var dashboard = _adminService.GetDashboard();
                return Ok(dashboard);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dashboard");
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}