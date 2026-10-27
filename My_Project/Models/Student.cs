using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace My_Project.Models
{
    public class Student
    {
        [Key]
        public int StudentID { get; set; }

        public int UserID { get; set; }
        [ForeignKey("UserID")]
        public User? User { get; set; }

        public string? Address { get; set; }

        public ICollection<Enrollment>? Enrollments { get; set; }
        public ICollection<Attendance>? Attendances { get; set; }
        public ICollection<Submission>? Submissions { get; set; }
        public ICollection<Payment>? Payments { get; set; }
    }
}