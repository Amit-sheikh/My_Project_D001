using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace My_Project.Models
{
    public class Enrollment
    {
        [Key]
        public int EnrollmentID { get; set; }

        public int StudentID { get; set; }
        [ForeignKey("StudentID")]
        public Student? Student { get; set; }

        public int CourseID { get; set; }
        [ForeignKey("CourseID")]
        public Course? Course { get; set; }

        public DateTime EnrollmentDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Active";

       
        public string? CertificateID { get; set; } 
        public DateTime? CompletedDate { get; set; } 
    }
}