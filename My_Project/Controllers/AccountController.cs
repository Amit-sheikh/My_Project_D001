using Microsoft.AspNetCore.Mvc;
using My_Project.Data;
using My_Project.Models;

namespace My_Project.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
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
                user.Role = "Student";
                user.CreatedAt = DateTime.Now;

                _context.Users.Add(user);
                _context.SaveChanges();

                var student = new Student
                {
                    UserID = user.UserID
                };
                _context.Students.Add(student);
                _context.SaveChanges();

                TempData["Success"] = "Registration successful! Please login.";
                return RedirectToAction("Login");
            }

            return View(user);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.PasswordHash == password);
            if (user != null)
            {
                HttpContext.Session.SetInt32("UserID", user.UserID);
                HttpContext.Session.SetString("UserName", user.FullName);
                HttpContext.Session.SetString("UserRole", user.Role);

                if (user.Role == "Admin") return RedirectToAction("Index", "Admin");
                if (user.Role == "Teacher") return RedirectToAction("Index", "Home");
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Invalid Email or Password!";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}