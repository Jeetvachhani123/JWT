namespace JWT.Web.Models;
public class CurrentUser
{
    public bool IsAuthenticated { get; init; }
    public string? UserId { get; init; }
    public string? Email { get; init; }
    public string? FullName { get; init; }
    public string? Role { get; init; }
    public string? Token { get; init; }
    public bool IsAdmin => string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase);
    public bool IsStudent => string.Equals(Role, "Student", StringComparison.OrdinalIgnoreCase);
    public bool IsTeacher => string.Equals(Role, "Teacher", StringComparison.OrdinalIgnoreCase);
    public static CurrentUser Guest => new()
    {
        IsAuthenticated = false,
        Role = string.Empty
    };
}