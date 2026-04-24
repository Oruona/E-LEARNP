using E_LEARNP.Data;
using E_LEARNP.Models;
using E_LEARNP.Models.ViewModel;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Threading.Tasks;

namespace E_LEARNP.Controllers
{
    public class SchoolsController : Controller
    {
        private readonly ELContext _context;

        public SchoolsController(ELContext context)
        {
            _context = context;
        }

        // GET: Schools
        public async Task<IActionResult> Index()
        {
            var schools = await _context.Schools.ToListAsync();
            return View(schools);
        }

        // GET: Schools/Create
        public IActionResult Create()
        {
            return View(new SchoolViewModel());
        }

        // POST: Schools/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SchoolViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            byte[] logoBytes = null;

            if (model.LogoFile != null)
            {
                using var ms = new MemoryStream();
                await model.LogoFile.CopyToAsync(ms);
                logoBytes = ms.ToArray();
            }

            var school = new School
            {
                Name = model.Name,
                Address = model.Address,
                City = model.City,
                State = model.State,
                Phone = model.Phone,
                Email = model.Email,
                Logo = logoBytes
            };

            _context.Schools.Add(school);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Schools/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var school = await _context.Schools.FindAsync(id);
            if (school == null) return NotFound();

            var vm = new SchoolViewModel
            {
                Id = school.Id,
                Name = school.Name,
                Address = school.Address,
                City = school.City,
                State = school.State,
                Phone = school.Phone,
                Email = school.Email,
                ExistingLogo = school.Logo
            };

            return View(vm);
        }

        // POST: Schools/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SchoolViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var school = await _context.Schools.FindAsync(model.Id);
            if (school == null) return NotFound();

            school.Name = model.Name;
            school.Address = model.Address;
            school.City = model.City;
            school.State = model.State;
            school.Phone = model.Phone;
            school.Email = model.Email;

            if (model.LogoFile != null)
            {
                using var ms = new MemoryStream();
                await model.LogoFile.CopyToAsync(ms);
                school.Logo = ms.ToArray();
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Schools/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var school = await _context.Schools.FindAsync(id);
            if (school == null) return NotFound();

            return View(school);
        }

        // POST: Schools/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var school = await _context.Schools.FindAsync(id);
            if (school == null) return NotFound();

            _context.Schools.Remove(school);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
