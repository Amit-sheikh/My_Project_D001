using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace My_Project.Models
{
    public class Course
    {
        [Key]
        public int CourseID { get; set; }

        public string CourseTitle { get; set; } = string.Empty;

        public string? Description { get; set; }

       
        [Display(Name = "Starting Date")]
        public DateTime? StartDate { get; set; } 

        [Display(Name = "Class Schedule")]
        public string? Schedule { get; set; } 

        [Display(Name = "Course Content")]
        public string? CourseContent { get; set; } 
        

        public int? DurationWeeks { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Fee { get; set; }

        
        public bool IsCompleted { get; set; } = false;

        public int? TeacherID { get; set; }
        [ForeignKey("TeacherID")]
        public Teacher? Teacher { get; set; }

        public ICollection<Enrollment>? Enrollments { get; set; }
        public ICollection<OnlineClass>? OnlineClasses { get; set; }
        public ICollection<Assignment>? Assignments { get; set; }
        public ICollection<Payment>? Payments { get; set; }
    }
}