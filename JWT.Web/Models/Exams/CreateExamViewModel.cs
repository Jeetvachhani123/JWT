using System.ComponentModel.DataAnnotations;

namespace JWT.Web.Models.Exams;
public class CreateExamViewModel
{
    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;
    [Required]
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;
    [Range(1, 500)]
    [Display(Name = "Total Questions")]
    public int TotalQuestions { get; set; }
    [Range(1, 1000)]
    [Display(Name = "Total Marks")]
    public int TotalMarks { get; set; }
    [Range(0, 1000)]
    [Display(Name = "Passing Marks")]
    public int PassingMarks { get; set; }
    [Display(Name = "Start Time")]
    [DataType(DataType.DateTime)]
    public DateTime StartTime { get; set; } = DateTime.UtcNow;
    [Display(Name = "End Time")]
    [DataType(DataType.DateTime)]
    public DateTime EndTime { get; set; } = DateTime.UtcNow.AddHours(1);
    [Range(1, 600)]
    [Display(Name = "Duration (minutes)")]
    public int DurationInMinutes { get; set; }
    [Display(Name = "Subject")]
    public int? SubjectId { get; set; }
    [Display(Name = "Class")]
    public int? ClassId { get; set; }
}