using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using My_Project.Data;

namespace My_Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var courses = _context.Courses
                .Include(c => c.Teacher)
                .ThenInclude(t => t!.User)
                .ToList();
            return View(courses);
        }

        [HttpGet]
        public IActionResult VerifyCertificate()
        {
            return View();
        }

        [HttpPost]
        public IActionResult VerifyCertificate(string certificateId)
        {
            if (string.IsNullOrWhiteSpace(certificateId))
            {
                ViewBag.Error = "Please enter a valid Certificate ID.";
                return View();
            }

            var enrollment = _context.Enrollments
                .Include(e => e.Student).ThenInclude(s => s!.User)
                .Include(e => e.Course).ThenInclude(c => c!.Teacher).ThenInclude(t => t!.User)
                .FirstOrDefault(e => e.CertificateID == certificateId.Trim());

            if (enrollment == null)
            {
                ViewBag.Error = "Invalid Certificate ID! No matching record found.";
                return View();
            }

            return View(enrollment);
        }
    }
}