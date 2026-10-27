using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace My_Project.Models
{
    public class Submission
    {
        [Key]
        public int SubmissionID { get; set; }

        public int AssignmentID { get; set; }
        [ForeignKey("AssignmentID")]
        public Assignment? Assignment { get; set; }

        public int StudentID { get; set; }
        [ForeignKey("StudentID")]
        public Student? Student { get; set; }

        public string? SubmissionFileLink { get; set; }
        public DateTime SubmittedAt { get; set; } = DateTime.Now;
        public int? ObtainedMarks { get; set; }
        public string? Feedback { get; set; }
    }
}