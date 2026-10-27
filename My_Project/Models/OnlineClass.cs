using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace My_Project.Models
{
    public class OnlineClass
    {
        [Key]
        public int ClassID { get; set; }

        public int CourseID { get; set; }
        [ForeignKey("CourseID")]
        public Course? Course { get; set; }

        public string ClassTitle { get; set; } = string.Empty;
        public string MeetingLink { get; set; } = string.Empty;
        public DateTime ClassSchedule { get; set; }

        public ICollection<Attendance>? Attendances { get; set; }
    }
}