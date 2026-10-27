using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace My_Project.Models
{
    public class Teacher
    {
        [Key]
        public int TeacherID { get; set; }

        public int UserID { get; set; }
        [ForeignKey("UserID")]
        public User? User { get; set; }

        public string? Qualification { get; set; }
        public string? Expertise { get; set; }

        public ICollection<Course>? Courses { get; set; }
    }
}