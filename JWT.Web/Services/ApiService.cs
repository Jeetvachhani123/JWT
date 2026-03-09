using JWT.Web.Models;
using JWT.Web.Models.Auth;
using JWT.Web.Models.Exams;
using JWT.Web.Models.Questions;
using JWT.Web.Models.Results;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
namespace JWT.Web.Services;
public class ApiService
{
    public const string TokenSessionKey = "JwtToken";
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<ApiService> _logger;
    public ApiService(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor, ILogger<ApiService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }
    public string? GetToken() => _httpContextAccessor.HttpContext?.Session.GetString(TokenSessionKey);
    public void SaveToken(string token) => _httpContextAccessor.HttpContext?.Session.SetString(TokenSessionKey, token);
    public void ClearToken() => _httpContextAccessor.HttpContext?.Session.Remove(TokenSessionKey);
    public async Task<ApiResult<string>> LoginAsync(LoginViewModel model)
    {
        var response = await CreateClient().PostAsJsonAsync("/api/Auth/login", model);
        var content = await response.Content.ReadAsStringAsync();
        if (response.IsSuccessStatusCode && !string.IsNullOrWhiteSpace(content))
        {
            var body = JsonConvert.DeserializeObject<AuthResponse>(content);
            if (!string.IsNullOrWhiteSpace(body?.Token))
            {
                SaveToken(body.Token!);
                return ApiResult<string>.Success(body.Token, body.Message);
            }
        }
        var errorBody = JsonConvert.DeserializeObject<BaseMessageResponse>(content);
        return ApiResult<string>.Failure(errorBody?.Message ?? "Unable to login.");
    }
    public async Task<ApiResult> RegisterAsync(RegisterViewModel model)
    {
        var response = await CreateClient().PostAsJsonAsync("/api/Auth/register", model);
        var content = await response.Content.ReadAsStringAsync();
        var body = JsonConvert.DeserializeObject<BaseMessageResponse>(content);
        if (response.IsSuccessStatusCode)
        {
            return ApiResult.Success(body?.Message ?? "User registered successfully.");
        }
        return ApiResult.Failure(body?.Message ?? "Unable to register user.");
    }
    public async Task<ApiResult<List<ExamViewModel>>> GetActiveExamsAsync()
    {
        return await GetTypedAsync<List<ExamViewModel>>("/api/Exam/active", "Unable to load active exams.");
    }
    public async Task<ApiResult<List<ExamViewModel>>> GetAllExamsAsync()
    {
        return await GetTypedAsync<List<ExamViewModel>>("/api/Exam/all", "Unable to load exams.");
    }
    public async Task<ApiResult<ExamViewModel>> GetExamByIdAsync(int id)
    {
        return await GetTypedAsync<ExamViewModel>($"/api/Exam/{id}", "Unable to load exam.");
    }
    public async Task<ApiResult> CreateExamAsync(CreateExamViewModel model)
    {
        var response = await CreateAuthorizedClient().PostAsJsonAsync("/api/Exam/create", model);
        var content = await response.Content.ReadAsStringAsync();
        var body = JsonConvert.DeserializeObject<BaseMessageResponse>(content);
        return response.IsSuccessStatusCode
            ? ApiResult.Success(body?.Message ?? "Exam created.")
            : ApiResult.Failure(body?.Message ?? "Unable to create exam.");
    }
    public async Task<ApiResult> SubmitResultAsync(SubmitResultViewModel model)
    {
        var dto = new { examId = model.ExamId, obtainedMarks = model.ObtainedMarks };
        var response = await CreateAuthorizedClient().PostAsJsonAsync("/api/Exam/submit-result", dto);
        var content = await response.Content.ReadAsStringAsync();
        var body = JsonConvert.DeserializeObject<BaseMessageResponse>(content);
        if (response.IsSuccessStatusCode)
        {
            return ApiResult.Success(body?.Message ?? "Result submitted successfully.");
        }
        var errorMessage = body?.Message ?? "Unable to submit result.";
        _logger.LogError("Failed to submit result: {Error}", errorMessage);
        return ApiResult.Failure(errorMessage);
    }
    public async Task<ApiResult<List<ResultViewModel>>> GetMyResultsAsync()
    {
        return await GetTypedAsync<List<ResultViewModel>>("/api/Exam/my-results", "Unable to load your results.");
    }
    public async Task<ApiResult<List<ResultViewModel>>> GetExamResultsAsync(int examId)
    {
        return await GetTypedAsync<List<ResultViewModel>>($"/api/Exam/results/{examId}", "Unable to load exam results.");
    }
    public async Task<ApiResult> DeleteExamAsync(int examId)
    {
        var response = await CreateAuthorizedClient().DeleteAsync($"/api/Exam/{examId}");
        var content = await response.Content.ReadAsStringAsync();
        var body = JsonConvert.DeserializeObject<BaseMessageResponse>(content);
        return response.IsSuccessStatusCode
            ? ApiResult.Success(body?.Message ?? "Exam deleted.")
            : ApiResult.Failure(body?.Message ?? "Unable to delete exam.");
    }
    public async Task<ApiResult> UpdateExamAsync(int examId, CreateExamViewModel model)
    {
        var response = await CreateAuthorizedClient().PutAsJsonAsync($"/api/Exam/{examId}", model);
        var content = await response.Content.ReadAsStringAsync();
        var body = JsonConvert.DeserializeObject<BaseMessageResponse>(content);
        return response.IsSuccessStatusCode
            ? ApiResult.Success(body?.Message ?? "Exam updated.")
            : ApiResult.Failure(body?.Message ?? "Unable to update exam.");
    }
    public async Task<ApiResult> PublishExamAsync(int examId)
    {
        var response = await CreateAuthorizedClient().PutAsync($"/api/Admin/exams/{examId}/publish", null);
        var content = await response.Content.ReadAsStringAsync();
        var body = JsonConvert.DeserializeObject<BaseMessageResponse>(content);
        return response.IsSuccessStatusCode
            ? ApiResult.Success(body?.Message ?? "Exam published successfully.")
            : ApiResult.Failure(body?.Message ?? "Unable to publish exam.");
    }
    public async Task<ApiResult> UnpublishExamAsync(int examId)
    {
        var response = await CreateAuthorizedClient().PutAsync($"/api/Admin/exams/{examId}/unpublish", null);
        var content = await response.Content.ReadAsStringAsync();
        var body = JsonConvert.DeserializeObject<BaseMessageResponse>(content);
        return response.IsSuccessStatusCode
            ? ApiResult.Success(body?.Message ?? "Exam unpublished successfully.")
            : ApiResult.Failure(body?.Message ?? "Unable to unpublish exam.");
    }
    public async Task<ApiResult<JObject?>> GetAdminDashboardAsync()
    {
        return await GetDynamicAsync("/api/Admin/dashboard", "Unable to load admin dashboard.");
    }
    public async Task<ApiResult<JArray?>> GetAllUsersAsync()
    {
        return await GetDynamicArrayAsync("/api/Admin/users/all", "Unable to load users.");
    }
    public async Task<ApiResult<JArray?>> GetAllSubjectsAsync()
    {
        return await GetDynamicArrayAsync("/api/Admin/subjects/all", "Unable to load subjects.");
    }
    public async Task<ApiResult<JArray?>> GetAllClassesAsync()
    {
        return await GetDynamicArrayAsync("/api/Admin/classes/all", "Unable to load classes.");
    }
    public async Task<ApiResult> DeleteUserAsync(int userId)
    {
        var response = await CreateAuthorizedClient().DeleteAsync($"/api/Admin/users/{userId}");
        var content = await response.Content.ReadAsStringAsync();
        var body = JsonConvert.DeserializeObject<BaseMessageResponse>(content);
        return response.IsSuccessStatusCode
            ? ApiResult.Success(body?.Message ?? "User deleted.")
            : ApiResult.Failure(body?.Message ?? "Unable to delete user.");
    }
    public async Task<ApiResult> DeleteSubjectAsync(int subjectId)
    {
        var response = await CreateAuthorizedClient().DeleteAsync($"/api/Admin/subjects/{subjectId}");
        var content = await response.Content.ReadAsStringAsync();
        var body = JsonConvert.DeserializeObject<BaseMessageResponse>(content);
        return response.IsSuccessStatusCode
            ? ApiResult.Success(body?.Message ?? "Subject deleted.")
            : ApiResult.Failure(body?.Message ?? "Unable to delete subject.");
    }
    public async Task<ApiResult> AssignClassTeacherAsync(int classId, int teacherId)
    {
        var response = await CreateAuthorizedClient().PutAsJsonAsync($"/api/Admin/classes/{classId}/teacher", teacherId);
        var content = await response.Content.ReadAsStringAsync();
        var body = JsonConvert.DeserializeObject<BaseMessageResponse>(content);
        return response.IsSuccessStatusCode
            ? ApiResult.Success(body?.Message ?? "Class teacher assigned.")
            : ApiResult.Failure(body?.Message ?? "Unable to assign class teacher.");
    }
    public async Task<ApiResult> EnrollStudentAsync(int classId, int studentId)
    {
        var dto = new { ClassId = classId, StudentUserId = studentId };
        var response = await CreateAuthorizedClient().PostAsJsonAsync("/api/Admin/students/enroll", dto);
        var content = await response.Content.ReadAsStringAsync();
        var body = JsonConvert.DeserializeObject<BaseMessageResponse>(content);
        return response.IsSuccessStatusCode
            ? ApiResult.Success(body?.Message ?? "Student enrolled.")
            : ApiResult.Failure(body?.Message ?? "Unable to enroll student.");
    }
    public async Task<ApiResult> AssignTeacherSubjectAsync(int teacherId, int subjectId, int classId)
    {
        var dto = new { TeacherId = teacherId, SubjectId = subjectId, ClassId = classId };
        var response = await CreateAuthorizedClient().PostAsJsonAsync("/api/Admin/teacher-subjects/assign", dto);
        var content = await response.Content.ReadAsStringAsync();
        var body = JsonConvert.DeserializeObject<BaseMessageResponse>(content);
        return response.IsSuccessStatusCode
            ? ApiResult.Success(body?.Message ?? "Teacher assigned to subject.")
            : ApiResult.Failure(body?.Message ?? "Unable to assign teacher to subject.");
    }
    public async Task<ApiResult> CreateUserAsync(object createUserDto)
    {
        var response = await CreateAuthorizedClient().PostAsJsonAsync("/api/Admin/users/create", createUserDto);
        var content = await response.Content.ReadAsStringAsync();
        var body = JsonConvert.DeserializeObject<BaseMessageResponse>(content);
        return response.IsSuccessStatusCode
            ? ApiResult.Success(body?.Message ?? "User created successfully.")
            : ApiResult.Failure(body?.Message ?? "Unable to create user.");
    }
    public async Task<ApiResult> UpdateUserRoleAsync(int userId, int newRole)
    {
        var response = await CreateAuthorizedClient().PutAsJsonAsync($"/api/Admin/users/{userId}/role", newRole);
        var content = await response.Content.ReadAsStringAsync();
        var body = JsonConvert.DeserializeObject<BaseMessageResponse>(content);
        return response.IsSuccessStatusCode
            ? ApiResult.Success(body?.Message ?? "User role updated successfully.")
            : ApiResult.Failure(body?.Message ?? "Unable to update user role.");
    }
    public async Task<ApiResult> CreateSubjectAsync(object createSubjectDto)
    {
        var response = await CreateAuthorizedClient().PostAsJsonAsync("/api/Admin/subjects/create", createSubjectDto);
        var content = await response.Content.ReadAsStringAsync();
        var body = JsonConvert.DeserializeObject<BaseMessageResponse>(content);
        return response.IsSuccessStatusCode
            ? ApiResult.Success(body?.Message ?? "Subject created successfully.")
            : ApiResult.Failure(body?.Message ?? "Unable to create subject.");
    }
    public async Task<ApiResult> CreateClassAsync(object createClassDto)
    {
        var response = await CreateAuthorizedClient().PostAsJsonAsync("/api/Admin/classes/create", createClassDto);
        var content = await response.Content.ReadAsStringAsync();
        var body = JsonConvert.DeserializeObject<BaseMessageResponse>(content);
        return response.IsSuccessStatusCode
            ? ApiResult.Success(body?.Message ?? "Class created successfully.")
            : ApiResult.Failure(body?.Message ?? "Unable to create class.");
    }
    public async Task<ApiResult<JArray?>> GetTeacherSubjectsAsync(int teacherId)
    {
        return await GetDynamicArrayAsync($"/api/Admin/teachers/{teacherId}/subjects", "Unable to load teacher subjects.");
    }
    public async Task<ApiResult<JArray?>> GetStudentsByClassAsync(int classId)
    {
        return await GetDynamicArrayAsync($"/api/Admin/students/class/{classId}", "Unable to load students.");
    }
    public async Task<ApiResult<JArray?>> GetTeachersAsync()
    {
        var result = await GetAllUsersAsync();
        if (result.Succeeded && result.Data != null)
        {
            var teachers = new JArray(result.Data.Where(u => 
                (u["role"]?.ToString() ?? u["Role"]?.ToString()) == "Teacher" ||
                (u["role"]?.ToString() ?? u["Role"]?.ToString()) == "3"));
            return ApiResult<JArray?>.Success(teachers);
        }
        return ApiResult<JArray?>.Failure(result.Message ?? "Unable to load teachers.");
    }
    public async Task<ApiResult<JArray?>> GetStudentsAsync()
    {
        var result = await GetAllUsersAsync();
        if (result.Succeeded && result.Data != null)
        {
            var students = new JArray(result.Data.Where(u => 
                (u["role"]?.ToString() ?? u["Role"]?.ToString()) == "Student" ||
                (u["role"]?.ToString() ?? u["Role"]?.ToString()) == "2"));
            return ApiResult<JArray?>.Success(students);
        }
        return ApiResult<JArray?>.Failure(result.Message ?? "Unable to load students.");
    }
    public async Task<ApiResult<JObject?>> GetTeacherDashboardAsync()
    {
        return await GetDynamicAsync("/api/Teacher/dashboard", "Unable to load teacher dashboard.");
    }
    public async Task<ApiResult<JArray?>> GetMyQuestionsAsync()
    {
        return await GetDynamicArrayAsync("/api/Teacher/questions/my", "Unable to load questions.");
    }
    public async Task<ApiResult<JArray?>> GetMyExamsAsync()
    {
        return await GetDynamicArrayAsync("/api/Teacher/exams/my", "Unable to load your exams.");
    }
    public async Task<ApiResult<JArray?>> GetAssignedExamsAsync()
    {
        return await GetDynamicArrayAsync("/api/Teacher/exams/assigned", "Unable to load assigned exams.");
    }
    public async Task<ApiResult<JArray?>> GetAssignedClassesAsync()
    {
        return await GetDynamicArrayAsync("/api/Teacher/classes/assigned", "Unable to load assigned classes.");
    }
    public async Task<ApiResult<JArray?>> GetAssignedSubjectsAsync()
    {
        return await GetDynamicArrayAsync("/api/Teacher/subjects/assigned", "Unable to load assigned subjects.");
    }
    public async Task<ApiResult<JArray?>> GetQuestionsBySubjectAsync(int subjectId)
    {
        return await GetDynamicArrayAsync($"/api/Teacher/questions/by-subject/{subjectId}", "Unable to load questions for subject.");
    }
    public async Task<ApiResult> CreateTeacherExamAsync(object createTeacherExamDto)
    {
        var response = await CreateAuthorizedClient().PostAsJsonAsync("/api/Teacher/exams/create", createTeacherExamDto);
        var content = await response.Content.ReadAsStringAsync();
        var body = JsonConvert.DeserializeObject<BaseMessageResponse>(content);
        return response.IsSuccessStatusCode
            ? ApiResult.Success(body?.Message ?? "Exam created successfully.")
            : ApiResult.Failure(body?.Message ?? "Unable to create exam.");
    }
    public async Task<ApiResult> PublishTeacherExamAsync(int examId)
    {
        var response = await CreateAuthorizedClient().PutAsync($"/api/Teacher/exams/{examId}/publish", null);
        var content = await response.Content.ReadAsStringAsync();
        var body = JsonConvert.DeserializeObject<BaseMessageResponse>(content);
        return response.IsSuccessStatusCode
            ? ApiResult.Success(body?.Message ?? "Exam published successfully.")
            : ApiResult.Failure(body?.Message ?? "Unable to publish exam.");
    }
    public async Task<ApiResult<JArray?>> GetExamResultsAsync(int examId, string role)
    {
        if (role == "Teacher")
            return await GetDynamicArrayAsync($"/api/Teacher/results/exam/{examId}", "Unable to load exam results.");       
        return await GetDynamicArrayAsync($"/api/Exam/results/{examId}", "Unable to load exam results.");
    }
    public async Task<ApiResult<JArray?>> GetClassResultsAsync(int classId)
    {
        return await GetDynamicArrayAsync($"/api/Teacher/results/class/{classId}", "Unable to load class results.");
    }
    public async Task<ApiResult> UpdateStudentMarksAsync(int resultId, int marks)
    {
        var response = await CreateAuthorizedClient().PutAsJsonAsync($"/api/Teacher/results/{resultId}/marks", marks);
        var content = await response.Content.ReadAsStringAsync();
        var body = JsonConvert.DeserializeObject<BaseMessageResponse>(content);
        return response.IsSuccessStatusCode
            ? ApiResult.Success(body?.Message ?? "Marks updated successfully.")
            : ApiResult.Failure(body?.Message ?? "Unable to update marks.");
    }
    public async Task<ApiResult<JObject?>> GetStudentDashboardAsync()
    {
        return await GetDynamicAsync("/api/Student/dashboard", "Unable to load student dashboard.");
    }
    public async Task<ApiResult<JArray?>> GetUpcomingExamsAsync()
    {
        return await GetDynamicArrayAsync("/api/Student/exams/upcoming", "Unable to load upcoming exams.");
    }
    public async Task<ApiResult<JArray?>> GetAvailableExamsAsync()
    {
        return await GetDynamicArrayAsync("/api/Student/exams/available", "Unable to load available exams.");
    }
    public async Task<ApiResult<JObject?>> GetExamDetailsAsync(int examId)
    {
        return await GetDynamicAsync($"/api/Student/exams/{examId}/details", "Unable to load exam details.");
    }
    public async Task<ApiResult<JObject?>> CanAttemptExamAsync(int examId)
    {
        return await GetDynamicAsync($"/api/Student/exams/{examId}/can-attempt", "Unable to check exam attempt status.");
    }
    public async Task<ApiResult> AttemptExamAsync(int examId)
    {
        var response = await CreateAuthorizedClient().PostAsJsonAsync($"/api/Student/exams/{examId}/attempt", new { });
        var content = await response.Content.ReadAsStringAsync();
        var body = JsonConvert.DeserializeObject<BaseMessageResponse>(content);
        return response.IsSuccessStatusCode
            ? ApiResult.Success(body?.Message ?? "Exam attempt started.")
            : ApiResult.Failure(body?.Message ?? "Unable to start exam attempt.");
    }
    public async Task<ApiResult<JObject?>> IsExamAttemptedAsync(int examId)
    {
        return await GetDynamicAsync($"/api/Student/exams/{examId}/attempted", "Unable to check if exam is attempted.");
    }
    public async Task<ApiResult<JObject?>> GetStudentResultDetailsAsync(int resultId)
    {
        return await GetDynamicAsync($"/api/Student/results/{resultId}", "Unable to load result details.");
    }
    public async Task<ApiResult<JArray?>> GetResultsBySubjectAsync(int subjectId)
    {
        return await GetDynamicArrayAsync($"/api/Student/results/subject/{subjectId}", "Unable to load results by subject.");
    }
    public async Task<ApiResult<JObject?>> GetStudentMarksheetAsync()
    {
        return await GetDynamicAsync("/api/Student/results/marksheet", "Unable to load marksheet.");
    }
    public async Task<ApiResult<JObject?>> GetExamForTakingAsync(int examId)
    {
        return await GetDynamicAsync($"/api/Student/exams/{examId}/take", "Unable to load exam.");
    }
    public async Task<ApiResult<JObject?>> SubmitExamAsync(object submitDto)
    {
        try
        {
            var response = await CreateAuthorizedClient().PostAsJsonAsync("/api/Student/exams/submit", submitDto);
            var content = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode && !string.IsNullOrWhiteSpace(content))
            {
                var data = JObject.Parse(content);
                return ApiResult<JObject?>.Success(data);
            }
            var message = ExtractErrorMessage(content) ?? "Unable to submit exam.";
            return ApiResult<JObject?>.Failure(message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error submitting exam");
            return ApiResult<JObject?>.Failure("Unable to submit exam.");
        }
    }
    private HttpClient CreateClient()
    {
        var client = _httpClientFactory.CreateClient("Api");
        client.DefaultRequestHeaders.Accept.Clear();
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        return client;
    }
    private HttpClient CreateAuthorizedClient()
    {
        var client = CreateClient();
        var token = GetToken();
        if (!string.IsNullOrWhiteSpace(token))
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        return client;
    }
    private async Task<ApiResult<T>> GetTypedAsync<T>(string path, string defaultError)
    {
        try
        {
            var response = await CreateAuthorizedClient().GetAsync(path);
            var content = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                var data = JsonConvert.DeserializeObject<T>(content);
                return ApiResult<T>.Success(data!);
            }
            var message = ExtractErrorMessage(content) ?? defaultError;
            return ApiResult<T>.Failure(message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling API: {Path}", path);
            return ApiResult<T>.Failure(defaultError);
        }
    }
    private async Task<ApiResult<JObject?>> GetDynamicAsync(string path, string defaultError)
    {
        try
        {
            var response = await CreateAuthorizedClient().GetAsync(path);
            var content = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode && !string.IsNullOrWhiteSpace(content))
            {
                var data = JObject.Parse(content);
                return ApiResult<JObject?>.Success(data);
            }
            var message = ExtractErrorMessage(content) ?? defaultError;
            return ApiResult<JObject?>.Failure(message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling API: {Path}", path);
            return ApiResult<JObject?>.Failure(defaultError);
        }
    }
    private async Task<ApiResult<JArray?>> GetDynamicArrayAsync(string path, string defaultError)
    {
        try
        {
            var response = await CreateAuthorizedClient().GetAsync(path);
            var content = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode && !string.IsNullOrWhiteSpace(content))
            {
                var data = JArray.Parse(content);
                return ApiResult<JArray?>.Success(data);
            }
            var message = ExtractErrorMessage(content) ?? defaultError;
            return ApiResult<JArray?>.Failure(message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling API: {Path}", path);
            return ApiResult<JArray?>.Failure(defaultError);
        }
    }
    private string? ExtractErrorMessage(string? content)
    {
        if (string.IsNullOrWhiteSpace(content)) return null;
        try
        {
            var obj = JObject.Parse(content);
            return obj["message"]?.ToString() ?? obj["Message"]?.ToString();
        }
        catch
        {
            return null;
        }
    }
    public async Task<ApiResult<List<QuestionViewModel>>> GetAllQuestionsAsync()
    {
        return await GetTypedAsync<List<QuestionViewModel>>("/api/Question", "Unable to load questions.");
    }
    public async Task<ApiResult<QuestionViewModel>> GetQuestionByIdAsync(int id)
    {
        return await GetTypedAsync<QuestionViewModel>($"/api/Question/{id}", "Unable to load question.");
    }
    public async Task<ApiResult> CreateQuestionAsync(CreateQuestionViewModel model)
    {
        var response = await CreateAuthorizedClient().PostAsJsonAsync("/api/Question", model);
        var content = await response.Content.ReadAsStringAsync();
        var body = ExtractErrorMessage(content) ?? "Unable to create question.";
        return response.IsSuccessStatusCode
            ? ApiResult.Success("Question created successfully.")
            : ApiResult.Failure(body);
    }
    public async Task<ApiResult> UpdateQuestionAsync(int id, QuestionViewModel model)
    {
        var response = await CreateAuthorizedClient().PutAsJsonAsync($"/api/Question/{id}", model);
        var content = await response.Content.ReadAsStringAsync();
        var body = ExtractErrorMessage(content) ?? "Unable to update question.";
        return response.IsSuccessStatusCode
            ? ApiResult.Success("Question updated successfully.")
            : ApiResult.Failure(body);
    }
    public async Task<ApiResult> DeleteQuestionAsync(int id)
    {
        var response = await CreateAuthorizedClient().DeleteAsync($"/api/Question/{id}");
        var content = await response.Content.ReadAsStringAsync();
        var body = ExtractErrorMessage(content) ?? "Unable to delete question.";
        return response.IsSuccessStatusCode
            ? ApiResult.Success("Question deleted successfully.")
            : ApiResult.Failure(body);
    }
    private record AuthResponse(string? Token, string? Message);
    private record BaseMessageResponse(string? Message);
}