using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace My_Project.Models
{
    [Table("Attendance")]
    public class Attendance
    {
        [Key]
        public int AttendanceID { get; set; }

        public int ClassID { get; set; }
        [ForeignKey("ClassID")]
        public OnlineClass? OnlineClass { get; set; }

        public int StudentID { get; set; }
        [ForeignKey("StudentID")]
        public Student? Student { get; set; }

        public bool IsPresent { get; set; } = false;
        public DateTime AttendedAt { get; set; } = DateTime.Now;
    }
}