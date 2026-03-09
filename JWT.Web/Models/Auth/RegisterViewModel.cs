using System.ComponentModel.DataAnnotations;

namespace JWT.Web.Models.Auth;
public class RegisterViewModel
{
    [Required]
    [StringLength(80)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
    public string Password { get; set; } = string.Empty;
    [Required]
    [Display(Name = "Role (Admin / Student / Teacher)")]
    public string Role { get; set; } = "Student";
}