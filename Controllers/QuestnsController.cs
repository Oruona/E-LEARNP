using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using E_LEARNP.Data;
using E_LEARNP.Models;

namespace E_LEARNP.Controllers
{
    public class QuestnsController : Controller
    {
        private readonly ELContext _context;

        public QuestnsController(ELContext context)
        {
            _context = context;
        }

        private int GetLoggedInSchoolId()
        {
            var schoolIdClaim = User.FindFirst("SchoolId")?.Value;
            return string.IsNullOrEmpty(schoolIdClaim) ? 0 : int.Parse(schoolIdClaim);
        }

        // GET: Questns
        public async Task<IActionResult> Index()
        {
            int schoolId = GetLoggedInSchoolId();
            var questions = await _context.Questns
                .Where(q => q.SchoolId == schoolId)
                .ToListAsync();

            return View(questions);
        }

        // GET: Questns/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            int schoolId = GetLoggedInSchoolId();
            var questn = await _context.Questns
                .FirstOrDefaultAsync(m => m.id == id && m.SchoolId == schoolId);

            if (questn == null) return NotFound();

            return View(questn);
        }

        // GET: Questns/Create
        public IActionResult Create()
        {
            var Terms = _context.Terms.OrderByDescending(s => s.StartDate).ToList();
            var Sessions = _context.Sessions.OrderByDescending(s => s.StartDate).ToList();

            ViewBag.Terms = new SelectList(Terms, "TermName", "TermName");
            ViewBag.Sessions = new SelectList(Sessions, "Name", "Name");

            return View();
        }

        // POST: Questns/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("id,Subject,Class,Session,Term,Examtype,Question")] Questn questn, string[] Options, string Answer)
        {
            if (ModelState.IsValid)
            {
                questn.SchoolId = GetLoggedInSchoolId();
                questn.Teacher = User.FindFirst("FullName")?.Value ?? User.Identity?.Name;

                if (Options != null && Options.Length > 0)
                {
                    questn.optns = string.Join("☀", Options);
                }

                questn.Answer = Answer;

                _context.Add(questn);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(questn);
        }

        // AJAX endpoint
        [HttpPost]
        public JsonResult Alpha([FromBody] Questn model, string[] Options, string Answer)
        {
            if (ModelState.IsValid)
            {
                model.SchoolId = GetLoggedInSchoolId();
                model.Teacher = User.FindFirst("FullName")?.Value ?? User.Identity?.Name;

                if (Options != null && Options.Length > 0)
                {
                    model.optns = string.Join("☀", Options);
                }

                model.Answer = Answer;

                _context.Questns.Add(model);
                _context.SaveChanges();

                return Json(new { status = "success" });
            }
            return Json(new { status = "error", message = "Invalid data." });
        }

        // GET: Questns/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            int schoolId = GetLoggedInSchoolId();
            var questn = await _context.Questns
                .FirstOrDefaultAsync(q => q.id == id && q.SchoolId == schoolId);

            if (questn == null) return NotFound();

            return View(questn);
        }

        // POST: Questns/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id,Subject,Class,Session,Term,Examtype,Question")] Questn questn, string[] Options, string Answer)
        {
            if (id != questn.id) return NotFound();

            // Always enforce claim-based scoping
            questn.SchoolId = GetLoggedInSchoolId();
            questn.Teacher = User.FindFirst("FullName")?.Value ?? User.Identity?.Name;

            if (ModelState.IsValid)
            {
                try
                {
                    // Rebuild options string from array
                    if (Options != null && Options.Length > 0)
                    {
                        questn.optns = string.Join("☀", Options);
                    }
                    else
                    {
                        questn.optns = string.Empty;
                    }

                    // Assign correct answer
                    questn.Answer = Answer;

                    _context.Update(questn);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!QuestnExists(questn.id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(questn);
        }


        // GET: Questns/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            int schoolId = GetLoggedInSchoolId();
            var questn = await _context.Questns
                .FirstOrDefaultAsync(m => m.id == id && m.SchoolId == schoolId);

            if (questn == null) return NotFound();

            return View(questn);
        }

        // POST: Questns/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            int schoolId = GetLoggedInSchoolId();
            var questn = await _context.Questns
                .FirstOrDefaultAsync(q => q.id == id && q.SchoolId == schoolId);

            if (questn != null)
            {
                _context.Questns.Remove(questn);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool QuestnExists(int id)
        {
            int schoolId = GetLoggedInSchoolId();
            return _context.Questns.Any(e => e.id == id && e.SchoolId == schoolId);
        }
    }
}
