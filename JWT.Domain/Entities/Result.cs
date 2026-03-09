using System;
using System.Collections.Generic;

namespace JWT.Domain.Entities
{
    public class Result
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public int ExamId { get; set; }
        public Exam Exam { get; set; } = null!;
        public int? StudentId { get; set; }
        public Student? Student { get; set; }
        public int ObtainedMarks { get; set; }
        public decimal Percentage { get; set; }
        public bool IsPassed { get; set; }
        public string Grade { get; set; } = string.Empty;
        public DateTime AttemptedAt { get; set; } = DateTime.UtcNow;
        public ICollection<StudentAnswer> StudentAnswers { get; set; }
            = new List<StudentAnswer>();
    }
}