using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using BCrypt.Net;
using E_LEARNP.Data;
using System.Linq;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.IO;
public class StudentAuthController : Controller
{
    private readonly ELContext _context;
    public StudentAuthController(ELContext context) { _context = context; }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(string username, string password)
    {
        var student = _context.Register_Students.FirstOrDefault(s => s.Username == username);
        if (student == null || !BCrypt.Net.BCrypt.Verify(password, student.PasswordHash))
        {
            ModelState.AddModelError("", "Invalid username or password");
            return View();
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, student.FullName),
            new Claim("StudentId", student.Id.ToString()),
            new Claim("Class", student.Class),
            new Claim("Username", student.Username)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        return RedirectToAction("Index", "StudentExam");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult GetStudentPhoto(int studentId)
    {
        var student = _context.Register_Students.FirstOrDefault(s => s.Id == studentId);

        if (student?.Image != null && student.Image.Length > 0)
        {
            // Student has a photo stored in DB
            return File(student.Image, "image/jpeg");
        }

        // Step 2: Try placeholder.png
        var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/placeholder.png");
        if (System.IO.File.Exists(path))
        {
            return File(System.IO.File.ReadAllBytes(path), "image/png");
        }

        // Step 3: Tiny 1x1 transparent GIF fallback (never fails)
        byte[] pixel = new byte[] {
        71,73,70,56,57,97,1,0,1,0,128,0,0,0,0,0,
        255,255,255,33,249,4,1,0,0,1,0,44,0,0,0,
        0,1,0,1,0,0,2,2,68,1,0,59
    };

        return File(pixel, "image/gif");
    }


}