using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using My_Project.Data;
using My_Project.Models;

namespace My_Project.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult CreateUser()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(User user, string qualification, string expertise)
        {
            ModelState.Remove("Teacher");
            ModelState.Remove("Student");
            ModelState.Remove("Role");

            if (_context.Users.Any(u => u.Email == user.Email))
            {
                ModelState.AddModelError("Email", "Email already exists!");
                return View(user);
            }

            if (ModelState.IsValid)
            {
                user.Role = "Teacher";
                user.CreatedAt = DateTime.Now;
                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                var teacher = new Teacher
                {
                    UserID = user.UserID,
                    Qualification = qualification,
                    Expertise = expertise
                };
                _context.Teachers.Add(teacher);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Teacher created successfully!";
                return RedirectToAction(nameof(Teachers));
            }
            return View(user);
        }

        [HttpGet]
        public IActionResult CreateCourse()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCourse(Course course)
        {
            if (ModelState.IsValid)
            {
                _context.Courses.Add(course);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Course created successfully!";
                return RedirectToAction("Index", "Course");
            }
            return View(course);
        }

        [HttpGet]
        public async Task<IActionResult> AssignTeacher(int? courseId)
        {
            if (courseId == null) return NotFound();

            var course = await _context.Courses.FindAsync(courseId);
            if (course == null) return NotFound();

            var teachers = await _context.Teachers
                .Include(t => t.User)
                .Select(t => new {
                    TeacherId = t.TeacherID,
                    FullName = t.User != null ? t.User.FullName : "Unknown"
                })
                .ToListAsync();

            ViewBag.Teachers = new SelectList(teachers, "TeacherId", "FullName");
            return View(course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignTeacher(int courseId, int teacherId)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course != null)
            {
                course.TeacherID = teacherId;
                _context.Update(course);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Teacher assigned successfully!";
            }
            return RedirectToAction("Index", "Course");
        }

        [HttpGet]
        public async Task<IActionResult> Teachers()
        {
            var teachers = await _context.Teachers
                .Include(t => t.User)
                .ToListAsync();
            return View(teachers);
        }

        [HttpGet]
        public async Task<IActionResult> EditTeacher(int id)
        {
            var teacher = await _context.Teachers
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.TeacherID == id);

            if (teacher != null && teacher.User != null)
            {
                ViewBag.Qualification = teacher.Qualification;
                ViewBag.Expertise = teacher.Expertise;
                return View(teacher.User);
            }

            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                return View(user);
            }
            return NotFound();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditTeacher(User user, string qualification, string expertise)
        {
            ModelState.Remove("Teacher");
            ModelState.Remove("Student");
            ModelState.Remove("Role");

            var existingUser = await _context.Users.FindAsync(user.UserID);
            if (existingUser != null)
            {
                existingUser.FullName = user.FullName;
                existingUser.Email = user.Email;
                existingUser.Phone = user.Phone;
                _context.Update(existingUser);

                var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.UserID == user.UserID);
                if (teacher != null)
                {
                    teacher.Qualification = qualification;
                    teacher.Expertise = expertise;
                    _context.Teachers.Update(teacher);
                }

                await _context.SaveChangesAsync();
                TempData["Success"] = "Teacher information updated successfully!";
                return RedirectToAction(nameof(Teachers));
            }
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTeacher(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher != null)
            {
                var user = await _context.Users.FindAsync(teacher.UserID);
                _context.Teachers.Remove(teacher);
                if (user != null)
                {
                    _context.Users.Remove(user);
                }
                await _context.SaveChangesAsync();
                TempData["Success"] = "Teacher deleted successfully!";
            }
            return RedirectToAction(nameof(Teachers));
        }

        [HttpGet]
        public async Task<IActionResult> Payments()
        {
            var payments = await _context.Payments
                .Include(p => p.Student)
                    .ThenInclude(s => s!.User)
                .Include(p => p.Course)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
            return View(payments);
        }

        [HttpGet]
        public async Task<IActionResult> Students()
        {
            var courses = await _context.Courses
                .Include(c => c.Teacher)
                    .ThenInclude(t => t!.User)
                .Include(c => c.Enrollments)
                .ToListAsync();
            return View(courses);
        }

        [HttpGet]
        public async Task<IActionResult> CourseStudents(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();

            var enrollments = await _context.Enrollments
                .Include(e => e.Student)
                    .ThenInclude(s => s!.User)
                .Include(e => e.Course)
                .Where(e => e.CourseID == id)
                .ToListAsync();

            ViewBag.CourseTitle = course.CourseTitle;
            ViewBag.CourseId = course.CourseID;
            return View(enrollments);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteEnrollment(int id)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment != null && enrollment.Status != "Completed")
            {
                enrollment.Status = "Completed";
                enrollment.CompletedDate = DateTime.Now;
                enrollment.CertificateID = $"TMS-CERT-{DateTime.Now.Year}-{enrollment.EnrollmentID:D4}";
                _context.Update(enrollment);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Student marked as completed and Certificate generated successfully!";
            }
            return RedirectToAction("CourseStudents", new { id = enrollment?.CourseID });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteCourse(int courseId)
        {
            var course = await _context.Courses
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.CourseID == courseId);

            if (course != null && !course.IsCompleted)
            {
                course.IsCompleted = true;
                if (course.Enrollments != null)
                {
                    foreach (var enrollment in course.Enrollments.Where(e => e.Status != "Completed"))
                    {
                        enrollment.Status = "Completed";
                        enrollment.CompletedDate = DateTime.Now;
                        enrollment.CertificateID = $"TMS-CERT-{DateTime.Now.Year}-{enrollment.EnrollmentID:D4}";
                    }
                }
                await _context.SaveChangesAsync();
                TempData["Success"] = "Entire Course and all enrolled students have been marked as completed successfully!";
            }
            return RedirectToAction(nameof(Students));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteEnrollment(int id)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment != null)
            {
                var payment = await _context.Payments
                    .FirstOrDefaultAsync(p => p.StudentID == enrollment.StudentID && p.CourseID == enrollment.CourseID);

                if (payment != null)
                {
                    _context.Payments.Remove(payment);
                }
                _context.Enrollments.Remove(enrollment);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Student removed from the course successfully!";
            }
            return RedirectToAction(nameof(Students));
        }

        [HttpGet]
        public async Task<IActionResult> EditCourse(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();
            return View(course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCourse(int id, Course course)
        {
            if (id != course.CourseID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(course);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Course updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Courses.Any(e => e.CourseID == course.CourseID))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction("Index", "Course");
            }
            return View(course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course != null)
            {
                var enrollments = _context.Enrollments.Where(e => e.CourseID == id);
                _context.Enrollments.RemoveRange(enrollments);
                var payments = _context.Payments.Where(p => p.CourseID == id);
                _context.Payments.RemoveRange(payments);
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Course deleted successfully!";
            }
            return RedirectToAction("Index", "Course");
        }
    }
}