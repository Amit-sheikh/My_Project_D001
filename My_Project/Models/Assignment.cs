using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace My_Project.Models
{
    public class Assignment
    {
        [Key]
        public int AssignmentID { get; set; }

        public int CourseID { get; set; }
        [ForeignKey("CourseID")]
        public Course? Course { get; set; }

        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public int TotalMarks { get; set; }

        public ICollection<Submission>? Submissions { get; set; }
    }
}