using Microsoft.AspNetCore.Mvc;
using My_Project.Data;
using My_Project.Models;

namespace My_Project.Controllers
{
    public class AssignmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AssignmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Create(int courseId)
        {
            var course = _context.Courses.Find(courseId);
            if (course == null)
            {
                return NotFound();
            }

            
            if (course.IsCompleted)
            {
                TempData["Error"] = "This course is already completed. You cannot create new assignments.";
                return RedirectToAction("Index", "Teacher");
            }

            ViewBag.Course = course;
            var assignment = new Assignment
            {
                CourseID = courseId,
                DueDate = DateTime.Now.AddDays(7)
            };

            return View(assignment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Assignment assignment, DateTime dueDateOnly, TimeSpan dueTimeOnly)
        {
            var course = _context.Courses.Find(assignment.CourseID);
            if (course != null && course.IsCompleted)
            {
                TempData["Error"] = "This course is already completed. You cannot create new assignments.";
                return RedirectToAction("Index", "Teacher");
            }

            
            assignment.DueDate = dueDateOnly.Date.Add(dueTimeOnly);

            if (ModelState.IsValid)
            {
                _context.Assignments.Add(assignment);
                _context.SaveChanges();
                TempData["Success"] = "Assignment created successfully!";
                return RedirectToAction("Index", "Teacher");
            }
            ViewBag.Course = course;
            return View(assignment);
        }
    }
}