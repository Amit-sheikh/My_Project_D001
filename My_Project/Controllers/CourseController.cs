using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using My_Project.Data;
using My_Project.Models;

namespace My_Project.Controllers
{
    public class CourseController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CourseController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var courses = _context.Courses
                .Include(c => c.Teacher)
                    .ThenInclude(t => t!.User)
                .ToList();

            int? userId = HttpContext.Session.GetInt32("UserID");
            string? role = HttpContext.Session.GetString("UserRole");

            var enrolledCourseIds = new List<int>();

            if (userId != null && role == "Student")
            {
               
                var student = _context.Students.FirstOrDefault(s => s.UserID == userId.Value);
                if (student != null)
                {
                    
                    enrolledCourseIds = _context.Enrollments
                        .Where(e => e.StudentID == student.StudentID)
                        .Select(e => e.CourseID)
                        .ToList();
                }
            }

            ViewBag.EnrolledCourseIds = enrolledCourseIds;

            return View(courses);
        }
    }
}