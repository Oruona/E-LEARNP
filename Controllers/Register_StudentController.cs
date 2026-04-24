using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using E_LEARNP.Data;
using E_LEARNP.Models;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace E_LEARNP.Controllers
{
    public class Register_StudentController : Controller
    {
        private readonly ELContext _context;

        public Register_StudentController(ELContext context)
        {
            _context = context;
        }

        // Helper: get logged-in SchoolId from claims
        private int GetLoggedInSchoolId()
        {
            var schoolIdClaim = User.FindFirst("SchoolId")?.Value;
            return string.IsNullOrEmpty(schoolIdClaim) ? 0 : int.Parse(schoolIdClaim);
        }

        // GET: Register_Student
        public async Task<IActionResult> Index()
        {
            int schoolId = GetLoggedInSchoolId();

            var students = await _context.Register_Students
                .Include(s => s.School)
                .Include(s => s.PhoneNumbers)
                .Where(s => s.SchoolId == schoolId)
                .ToListAsync();

            return View(students);
        }

        // GET: Register_Student/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            int schoolId = GetLoggedInSchoolId();

            var student = await _context.Register_Students
                .Include(s => s.School)
                .Include(s => s.PhoneNumbers)
                .FirstOrDefaultAsync(m => m.Id == id && m.SchoolId == schoolId);

            if (student == null) return NotFound();

            return View(student);
        }

        [HttpPost]
        public async Task<IActionResult> SaveStudent(Register_Student student,
                                                    List<StudentPhone> PhoneNumbers,
                                                    IFormFile ImageFile)
        {
            int schoolId = GetLoggedInSchoolId();
            student.SchoolId = schoolId;

            student.PasswordHash = BCrypt.Net.BCrypt.HashPassword(student.PasswordHash);

            if (ImageFile != null && ImageFile.Length > 0)
            {
                using var ms = new MemoryStream();
                await ImageFile.CopyToAsync(ms);
                student.Image = ms.ToArray();
            }

            if (PhoneNumbers != null)
            {
                student.PhoneNumbers = PhoneNumbers
                    .Where(p => !string.IsNullOrWhiteSpace(p.PhoneNumber))
                    .ToList();
            }

            if (student.Id > 0)
            {
                var existing = await _context.Register_Students
                    .Include(s => s.PhoneNumbers)
                    .FirstOrDefaultAsync(s => s.Id == student.Id && s.SchoolId == schoolId);

                if (existing != null)
                {
                    _context.Entry(existing).CurrentValues.SetValues(student);

                    _context.StudentPhones.RemoveRange(existing.PhoneNumbers);

                    foreach (var ph in student.PhoneNumbers)
                        existing.PhoneNumbers.Add(ph);
                }
            }
            else
            {
                _context.Register_Students.Add(student);
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        // GET: Register_Student/Create
        public IActionResult Create()
        {
            var model = new Register_Student
            {
                PhoneNumbers = new List<StudentPhone>()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Register_Student student)
        {
            int schoolId = GetLoggedInSchoolId();
            student.SchoolId = schoolId;

            if (ModelState.IsValid)
            {
                _context.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: Register_Student/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            int schoolId = GetLoggedInSchoolId();

            var student = await _context.Register_Students
                .Include(s => s.PhoneNumbers)
                .FirstOrDefaultAsync(s => s.Id == id && s.SchoolId == schoolId);

            if (student == null) return NotFound();

            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Register_Student updatedStudent, IFormFile PhotoFile)
        {
            int schoolId = GetLoggedInSchoolId();

            if (id != updatedStudent.Id) return NotFound();

            var existingStudent = await _context.Register_Students
                .Include(s => s.PhoneNumbers)
                .FirstOrDefaultAsync(s => s.Id == id && s.SchoolId == schoolId);

            if (existingStudent == null) return NotFound();

            if (!ModelState.IsValid) return View(updatedStudent);

            _context.Entry(existingStudent).CurrentValues.SetValues(updatedStudent);

            _context.StudentPhones.RemoveRange(existingStudent.PhoneNumbers);

            if (updatedStudent.PhoneNumbers != null)
            {
                existingStudent.PhoneNumbers = updatedStudent.PhoneNumbers
                    .Where(p => !string.IsNullOrWhiteSpace(p.PhoneNumber))
                    .ToList();
            }

            if (PhotoFile != null && PhotoFile.Length > 0)
            {
                using var ms = new MemoryStream();
                await PhotoFile.CopyToAsync(ms);
                existingStudent.Image = ms.ToArray();
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Register_Student/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            int schoolId = GetLoggedInSchoolId();

            var student = await _context.Register_Students
                .FirstOrDefaultAsync(m => m.Id == id && m.SchoolId == schoolId);

            if (student == null) return NotFound();

            return View(student);
        }

        // POST: Register_Student/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            int schoolId = GetLoggedInSchoolId();

            var student = await _context.Register_Students
                .FirstOrDefaultAsync(s => s.Id == id && s.SchoolId == schoolId);

            if (student != null)
            {
                _context.Register_Students.Remove(student);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool Register_StudentExists(int id)
        {
            int schoolId = GetLoggedInSchoolId();
            return _context.Register_Students.Any(e => e.Id == id && e.SchoolId == schoolId);
        }
    }
}
