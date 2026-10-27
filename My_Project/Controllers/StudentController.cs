using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using My_Project.Data;
using My_Project.Models;
using System.Text.Json;

namespace My_Project.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public StudentController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        private Student? GetCurrentStudent()
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            string? role = HttpContext.Session.GetString("UserRole");

            if (userId == null || role != "Student")
            {
                return null;
            }

            return _context.Students.FirstOrDefault(s => s.UserID == userId.Value);
        }

        public IActionResult Index()
        {
            var student = GetCurrentStudent();
            if (student == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var enrollments = _context.Enrollments
                .Include(e => e.Course)
                .ThenInclude(c => c!.Teacher)
                .ThenInclude(t => t!.User)
                .Where(e => e.StudentID == student.StudentID)
                .ToList();

            var payments = _context.Payments
                .Where(p => p.StudentID == student.StudentID)
                .ToDictionary(p => p.CourseID, p => p.PaymentID);

            ViewBag.CoursePayments = payments;

            return View(enrollments);
        }

        public IActionResult Enroll(int courseId)
        {
            var student = GetCurrentStudent();
            if (student == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var course = _context.Courses.Find(courseId);
            if (course == null) return NotFound();

            var existingEnrollment = _context.Enrollments
                .FirstOrDefault(e => e.CourseID == courseId && e.StudentID == student.StudentID);

           
            if (existingEnrollment != null && existingEnrollment.Status == "Active")
            {
                TempData["Info"] = "You are already enrolled in this course.";
                return RedirectToAction("Index", "Course");
            }

            ViewBag.Course = course;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Enroll(int courseId, decimal amountPaid)
        {
            var student = GetCurrentStudent();
            if (student == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var course = _context.Courses.Find(courseId);
            if (course == null) return NotFound();

            string tranId = "TRAN_" + Guid.NewGuid().ToString().Substring(0, 10);

            string storeId = _configuration["SSLCommerz:StoreId"] ?? "testbox";
            string storePassword = _configuration["SSLCommerz:StorePassword"] ?? "testbox@ssl";
            bool isLive = _configuration.GetValue<bool>("SSLCommerz:IsLive");

            string gatewayUrl = isLive
                ? "https://securepay.sslcommerz.com/gwprocess/v4/api.php"
                : "https://sandbox.sslcommerz.com/gwprocess/v4/api.php";

            var requestData = new Dictionary<string, string>
            {
                { "store_id", storeId },
                { "store_passwd", storePassword },
                { "total_amount", amountPaid.ToString() },
                { "currency", "BDT" },
                { "tran_id", tranId },
                { "success_url", Url.Action("PaymentSuccess", "Student", new { courseId = courseId, studentId = student.StudentID, tranId = tranId, amount = amountPaid }, Request.Scheme)! },
                { "fail_url", Url.Action("PaymentFail", "Student", new { courseId = courseId }, Request.Scheme)! },
                { "cancel_url", Url.Action("PaymentCancel", "Student", new { courseId = courseId }, Request.Scheme)! },

                { "cus_name", student.User?.FullName ?? "Student" },
                { "cus_email", student.User?.Email ?? "student@gmail.com" },
                { "cus_add1", "Dhaka" },
                { "cus_city", "Dhaka" },
                { "cus_country", "Bangladesh" },
                { "cus_phone", "01700000000" },

                { "shipping_method", "No" },
                { "product_name", course.CourseTitle ?? "Online Course" },
                { "product_category", "Education" },
                { "product_profile", "general" }
            };

            using (var client = new HttpClient())
            {
                var content = new FormUrlEncodedContent(requestData);
                var response = client.PostAsync(gatewayUrl, content).Result;
                if (response.IsSuccessStatusCode)
                {
                    var responseString = response.Content.ReadAsStringAsync().Result;

                    using (var doc = JsonDocument.Parse(responseString))
                    {
                        var root = doc.RootElement;
                        if (root.TryGetProperty("status", out var statusProp) && statusProp.GetString() == "SUCCESS")
                        {
                            string gatewayPageURL = root.GetProperty("GatewayPageURL").GetString()!;
                            return Redirect(gatewayPageURL);
                        }
                    }
                }
            }

            TempData["Error"] = "Payment gateway initialization failed. Please try again.";
            return RedirectToAction("Index");
        }

        public IActionResult PaymentSuccess(int courseId, int studentId, string tranId, decimal amount)
        {
            var student = _context.Students.FirstOrDefault(s => s.StudentID == studentId);
            if (student == null)
            {
                TempData["Error"] = "Student verification failed after payment.";
                return RedirectToAction("Login", "Account");
            }

            bool paymentExists = _context.Payments.Any(p => p.TransactionID == tranId);
            if (!paymentExists)
            {
                var payment = new Payment
                {
                    StudentID = student.StudentID,
                    CourseID = courseId,
                    AmountPaid = amount,
                    SenderPhoneNumber = "SSLCommerz",
                    TransactionID = tranId,
                    PaymentDate = DateTime.Now,
                    PaymentStatus = "Completed"
                };
                _context.Payments.Add(payment);
            }

            var existingEnrollment = _context.Enrollments
                .FirstOrDefault(e => e.CourseID == courseId && e.StudentID == student.StudentID);

            if (existingEnrollment != null)
            {
                existingEnrollment.Status = "Active";
                existingEnrollment.EnrollmentDate = DateTime.Now;
            }
            else
            {
                var newEnrollment = new Enrollment
                {
                    CourseID = courseId,
                    StudentID = student.StudentID,
                    EnrollmentDate = DateTime.Now,
                    Status = "Active"
                };
                _context.Enrollments.Add(newEnrollment);
            }

            _context.SaveChanges();

            TempData["Success"] = "Payment successful! You are now successfully enrolled in the course.";
            return RedirectToAction("Index");
        }

        public IActionResult PaymentFail(int courseId)
        {
            TempData["Error"] = "Payment failed! Please try again.";
            return RedirectToAction("Index");
        }

        public IActionResult PaymentCancel(int courseId)
        {
            TempData["Error"] = "Payment was cancelled.";
            return RedirectToAction("Index");
        }

        public IActionResult DownloadInvoice(int paymentId)
        {
            var student = GetCurrentStudent();
            if (student == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var payment = _context.Payments
                .Include(p => p.Course)
                .Include(p => p.Student)
                .ThenInclude(s => s!.User)
                .FirstOrDefault(p => p.PaymentID == paymentId && p.StudentID == student.StudentID);

            if (payment == null)
            {
                TempData["Error"] = "Invoice not found or unauthorized access.";
                return RedirectToAction("Index");
            }

            return View(payment);
        }

        public IActionResult ClassLinks(int courseId)
        {
            var student = GetCurrentStudent();
            if (student == null) return RedirectToAction("Login", "Account");

            var enrollment = _context.Enrollments
                .FirstOrDefault(e => e.CourseID == courseId && e.StudentID == student.StudentID && e.Status == "Active");

            if (enrollment == null)
            {
                TempData["Error"] = "Your enrollment for this course is not active yet.";
                return RedirectToAction("Index");
            }

            var onlineClasses = _context.OnlineClasses
                .Where(c => c.CourseID == courseId)
                .OrderByDescending(c => c.ClassSchedule)
                .ToList();

            ViewBag.Course = _context.Courses.Find(courseId);
            return View(onlineClasses);
        }

        public IActionResult MyAttendance(int courseId)
        {
            var student = GetCurrentStudent();
            if (student == null) return RedirectToAction("Login", "Account");

            var attendances = _context.Attendances
                .Include(a => a.OnlineClass)
                .Where(a => a.StudentID == student.StudentID && a.OnlineClass!.CourseID == courseId)
                .OrderByDescending(a => a.AttendedAt)
                .ToList();

            ViewBag.Course = _context.Courses.Find(courseId);
            return View(attendances);
        }

        public IActionResult Assignments(int courseId)
        {
            var student = GetCurrentStudent();
            if (student == null) return RedirectToAction("Login", "Account");

            var assignments = _context.Assignments
                .Where(a => a.CourseID == courseId)
                .Include(a => a.Submissions!.Where(s => s.StudentID == student.StudentID))
                .OrderByDescending(a => a.DueDate)
                .ToList();

            ViewBag.Course = _context.Courses.Find(courseId);
            return View(assignments);
        }

        [HttpPost]
        public IActionResult SubmitAssignment(int assignmentId, string submissionFileLink)
        {
            var student = GetCurrentStudent();
            if (student == null) return RedirectToAction("Login", "Account");

            var assignment = _context.Assignments.Find(assignmentId);
            if (assignment == null) return NotFound();

            var existingSubmission = _context.Submissions
                .FirstOrDefault(s => s.AssignmentID == assignmentId && s.StudentID == student.StudentID);

            if (existingSubmission != null)
            {
                existingSubmission.SubmissionFileLink = submissionFileLink;
                existingSubmission.SubmittedAt = DateTime.Now;
            }
            else
            {
                var submission = new Submission
                {
                    AssignmentID = assignmentId,
                    StudentID = student.StudentID,
                    SubmissionFileLink = submissionFileLink,
                    SubmittedAt = DateTime.Now
                };
                _context.Submissions.Add(submission);
            }

            _context.SaveChanges();
            return RedirectToAction("Assignments", new { courseId = assignment.CourseID });
        }

        [HttpGet]
        public async Task<IActionResult> Certificate(int id)
        {
            var student = GetCurrentStudent();
            if (student == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var enrollment = await _context.Enrollments
                .Include(e => e.Student).ThenInclude(s => s!.User)
                .Include(e => e.Course).ThenInclude(c => c!.Teacher).ThenInclude(t => t!.User)
                .FirstOrDefaultAsync(e => e.EnrollmentID == id && e.StudentID == student.StudentID && e.Status == "Completed");

            if (enrollment == null)
            {
                TempData["Error"] = "Certificate not found or course not completed yet.";
                return RedirectToAction(nameof(Index));
            }

            return View(enrollment);
        }
    }
}