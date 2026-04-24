using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using E_LEARNP.Data;
using E_LEARNP.Models;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace E_LEARNP.Controllers
{
    public class AuthController : Controller
    {
        private readonly ELContext _context;

        public AuthController(ELContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            // Student login
            var student = _context.Register_Students.FirstOrDefault(s => s.Username == username);
            if (student != null && BCrypt.Net.BCrypt.Verify(password, student.PasswordHash))
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, student.FullName),
                    new Claim(ClaimTypes.NameIdentifier, student.Id.ToString()),
                    new Claim(ClaimTypes.Role, "Student"),
                    new Claim("Class", student.Class ?? ""),
                    new Claim("SchoolId", student.SchoolId?.ToString() ?? "")
                };

                await SignInUser(claims);
                return RedirectToAction("Index", "StudentExam");
            }

            // Teacher login
            var teacher = _context.Teachers.FirstOrDefault(t => t.Username == username);
            if (teacher != null && BCrypt.Net.BCrypt.Verify(password, teacher.PasswordHash))
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, teacher.Username),
                    new Claim("FullName", teacher.FullName),
                    new Claim(ClaimTypes.NameIdentifier, teacher.Id.ToString()),
                    new Claim(ClaimTypes.Role, "Teacher"),
                    new Claim("SchoolId", teacher.SchoolId.ToString())
                };

                await SignInUser(claims);
                return RedirectToAction("Dashboard", "Teachers");
            }

            // Admin login
            var admin = _context.Admins.FirstOrDefault(a => a.Username == username);
            if (admin != null && BCrypt.Net.BCrypt.Verify(password, admin.PasswordHash))
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, admin.FullName),
                    new Claim(ClaimTypes.NameIdentifier, admin.Id.ToString()),
                    new Claim(ClaimTypes.Role, "Admin"),
                    new Claim("SchoolId", admin.SchoolId.ToString())
                };

                await SignInUser(claims);
                return RedirectToAction("Index", "Admin");
            }

            ViewBag.Error = "Invalid username or password.";
            return View();
        }

        private async Task SignInUser(List<Claim> claims)
        {
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}
