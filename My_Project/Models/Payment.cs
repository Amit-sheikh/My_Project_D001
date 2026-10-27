using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace My_Project.Models
{
    public class Payment
    {
        [Key]
        public int PaymentID { get; set; }

        public int StudentID { get; set; }
        [ForeignKey("StudentID")]
        public Student? Student { get; set; }

        public int CourseID { get; set; }
        [ForeignKey("CourseID")]
        public Course? Course { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal AmountPaid { get; set; }
        public string SenderPhoneNumber { get; set; } = string.Empty;
        public string TransactionID { get; set; } = string.Empty;
        public DateTime PaymentDate { get; set; } = DateTime.Now;
        public string PaymentStatus { get; set; } = "Pending";
    }
}