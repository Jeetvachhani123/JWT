using System.ComponentModel.DataAnnotations;

namespace JWT.Web.Models.Results;
public class SubmitResultViewModel
{
    [Required]
    public int ExamId { get; set; }
    [Required]
    [Range(0, 1000)]
    [Display(Name = "Obtained Marks")]
    public int ObtainedMarks { get; set; }
}