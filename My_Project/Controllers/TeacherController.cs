using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using My_Project.Data;
using My_Project.Models;

namespace My_Project.Controllers
{
    public class TeacherController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TeacherController(ApplicationDbContext context)
        {
            _context = context;
        }

        private Teacher? GetCurrentTeacher()
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            string? role = HttpContext.Session.GetString("UserRole");

            if (userId == null || role != "Teacher")
            {
                return null;
            }

            return _context.Teachers.FirstOrDefault(t => t.UserID == userId.Value);
        }

        public IActionResult Index()
        {
            var teacher = GetCurrentTeacher();
            if (teacher == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var courses = _context.Courses
                .Include(c => c.Assignments)
                .Where(c => c.TeacherID == teacher.TeacherID)
                .ToList();

            var onlineClasses = _context.OnlineClasses
                .Include(oc => oc.Course)
                .Include(oc => oc.Attendances) 
                .Where(oc => oc.Course != null && oc.Course.TeacherID == teacher.TeacherID)
                .OrderByDescending(oc => oc.ClassSchedule)
                .ToList();

            ViewBag.OnlineClasses = onlineClasses;
            return View(courses);
        }

        public IActionResult CreateClass(int courseId)
        {
            var teacher = GetCurrentTeacher();
            if (teacher == null) return RedirectToAction("Login", "Account");

            var course = _context.Courses.Find(courseId);
            if (course == null) return NotFound();

            if (course.IsCompleted)
            {
                TempData["Error"] = "This course is already completed. You cannot schedule new classes.";
                return RedirectToAction("Index");
            }

            ViewBag.CourseID = course.CourseID;
            ViewBag.CourseTitle = course.CourseTitle;

            var onlineClass = new OnlineClass
            {
                CourseID = courseId,
                ClassSchedule = DateTime.Now.AddDays(1)
            };

            return View(onlineClass);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateClass(OnlineClass onlineClass, DateTime classDate, TimeSpan classTime)
        {
            var teacher = GetCurrentTeacher();
            if (teacher == null) return RedirectToAction("Login", "Account");

            
            onlineClass.ClassSchedule = classDate.Date.Add(classTime);

            var course = _context.Courses.Find(onlineClass.CourseID);
            if (course != null && course.IsCompleted)
            {
                TempData["Error"] = "This course is already completed. You cannot schedule new classes.";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                _context.OnlineClasses.Add(onlineClass);
                _context.SaveChanges();
                TempData["Success"] = "Online class scheduled successfully!";
                return RedirectToAction("Index");
            }

            if (course != null)
            {
                ViewBag.CourseID = course.CourseID;
                ViewBag.CourseTitle = course.CourseTitle;
            }
            return View(onlineClass);
        }

        public IActionResult ViewSubmissions(int assignmentId)
        {
            var teacher = GetCurrentTeacher();
            if (teacher == null) return RedirectToAction("Login", "Account");

            var assignment = _context.Assignments
                .Include(a => a.Course)
                .FirstOrDefault(a => a.AssignmentID == assignmentId);

            if (assignment == null) return NotFound();

            var submissions = _context.Submissions
                .Include(s => s.Student)
                    .ThenInclude(st => st!.User)
                .Where(s => s.AssignmentID == assignmentId)
                .OrderByDescending(s => s.SubmittedAt)
                .ToList();

            ViewBag.Assignment = assignment;
            return View(submissions);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GradeSubmission(int submissionId, int obtainedMarks, string? feedback)
        {
            var teacher = GetCurrentTeacher();
            if (teacher == null) return RedirectToAction("Login", "Account");

            var submission = _context.Submissions.Find(submissionId);
            if (submission == null) return NotFound();

            submission.ObtainedMarks = obtainedMarks;
            submission.Feedback = feedback;
            _context.SaveChanges();

            TempData["Success"] = "Grade and feedback saved successfully!";
            return RedirectToAction("ViewSubmissions", new { assignmentId = submission.AssignmentID });
        }

        public IActionResult TakeAttendance(int classId)
        {
            var teacher = GetCurrentTeacher();
            if (teacher == null) return RedirectToAction("Login", "Account");

            var onlineClass = _context.OnlineClasses
                .Include(c => c.Course)
                .FirstOrDefault(c => c.ClassID == classId);

            if (onlineClass == null) return NotFound();

            var enrolledStudents = _context.Enrollments
                .Include(e => e.Student)
                    .ThenInclude(s => s!.User)
                .Where(e => e.CourseID == onlineClass.CourseID)
                .Select(e => e.Student)
                .ToList();

            var existingAttendances = _context.Attendances
                .Where(a => a.ClassID == classId)
                .ToList();

            ViewBag.OnlineClass = onlineClass;
            ViewBag.ExistingAttendances = existingAttendances;

            return View(enrolledStudents);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult TakeAttendance(int classId, Dictionary<int, string> attendanceStatus)
        {
            var teacher = GetCurrentTeacher();
            if (teacher == null) return RedirectToAction("Login", "Account");

            if (attendanceStatus != null)
            {
                foreach (var item in attendanceStatus)
                {
                    int studentId = item.Key;
                    string status = item.Value;
                    bool isPresent = (status == "Present");

                    var existing = _context.Attendances
                        .FirstOrDefault(a => a.ClassID == classId && a.StudentID == studentId);

                    if (existing != null)
                    {
                        existing.IsPresent = isPresent;
                        existing.AttendedAt = DateTime.Now;
                    }
                    else
                    {
                        var attendance = new Attendance
                        {
                            ClassID = classId,
                            StudentID = studentId,
                            IsPresent = isPresent,
                            AttendedAt = DateTime.Now
                        };
                        _context.Attendances.Add(attendance);
                    }
                }

                _context.SaveChanges();
                TempData["Success"] = "Attendance updated successfully!"; 
            }

            
            return RedirectToAction("TakeAttendance", new { classId = classId });
        }
    }
}