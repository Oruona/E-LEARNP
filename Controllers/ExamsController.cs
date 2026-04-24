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
    public class ExamsController : Controller
    {
        private readonly ELContext _context;

        public ExamsController(ELContext context)
        {
            _context = context;
        }

        // GET: Exams
        public async Task<IActionResult> Index()
        {
            return View(await _context.Exams.ToListAsync());
        }

        // GET: Exams/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exam = await _context.Exams
                .FirstOrDefaultAsync(m => m.ExamId == id);
            if (exam == null)
            {
                return NotFound();
            }

            return View(exam);
        }
        [HttpGet]
        public JsonResult GetQuestionsWithScheduleStatus(string examId)
        {
            var scheduledIds = _context.ScheduledQuestions
                .Where(q => q.ExamId == examId && q.QuestionId.HasValue)
                .Select(q => q.QuestionId.Value)
                .ToList();

            var questions = _context.Questns
                .Select(q => new {
                    q.id,
                    q.Question,
                    q.optns,
                    q.Answer,
                    IsScheduled = scheduledIds.Contains(q.id)
                })
                .ToList();

            return Json(questions);
        }







        public string GenerateExamId(Exam model)
        {

            //     var terma = _context.Terms
            //.Include(t => t.Session)
            //.FirstOrDefault(t => t.Id == model.TermId);

            //     if (terma == null)
            //         return NotFound().ToString();

            //     // Now you can access the term name
            //     string termName = terma.TermName; // e.g. "First Term"
            //     string sessionName = terma.Session.Name; // e.g. "2024/2025"









            string subject = model.Subject?.ToUpper().Replace(" ", "") ?? "UNKNOWN";
            string className = model.Class?.ToUpper().Replace(" ", "") ?? "UNKNOWN";
            string term = model.Term?.ToUpper().Replace(" ", "") ?? "UNKNOWN";
            string session = model.Session?.Replace("/", "-") ?? "UNKNOWN";
            string date = model.StartDate.ToString("yyyyMMdd");
            string time = model.StartTime.ToString(@"hhmm");// Use HHmm for 24-hour format
            string examtype = model.ExamType?.ToUpper().Replace(" ", "") ?? "UNKNOWN";

            // Build base ID without suffix
            string baseId = $"{subject}-{className}-{term}-{session}-{date}-{time}-{examtype}";

            // Count how many exams already use this base ID
            int count = _context.Exams.Count(e => e.ExamId.StartsWith(baseId)) + 1;

            return $"{baseId}-EX{count:000}";
        }

        [HttpPost]

        public IActionResult CreateExam(Exam model)
        {
            if (model == null)
                return BadRequest("Model is null");

            model.ExamId = GenerateExamId(model);
            _context.Exams.Add(model);
            _context.SaveChanges();

            return Ok(model.ExamId);
        }





        // GET: Exams/Create
        public IActionResult Create()
        {
            var Terms = _context.Terms
        .OrderByDescending(s => s.StartDate)
        .ToList();

            var Sessions = _context.Sessions
        .OrderByDescending(s => s.StartDate)
        .ToList();

            ViewBag.Terms = new SelectList(Terms, "TermName", "TermName");


            ViewBag.Sessions = new SelectList(Sessions, "Name", "Name");



            return View();
        }

        // POST: Exams/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ExamId,Subject,Class,Session,Term,StartDate,EndDate,StartTime,DurationInMinutes,Teacher,IsFinalized,ExamType")] Exam exam)
        {
            if (ModelState.IsValid)
            {
                exam.ExamId = GenerateExamId(exam);
                _context.Add(exam);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(exam);
        }

        // GET: Exams/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exam = await _context.Exams.FindAsync(id);
            if (exam == null)
            {
                return NotFound();
            }
            return View(exam);
        }

        // POST: Exams/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("ExamId,Subject,Class,Session,Term,StartDate,EndDate,StartTime,DurationInMinutes,Teacher,IsFinalized,ExamType")] Exam exam)
        {
            if (id != exam.ExamId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(exam);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ExamExists(exam.ExamId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(exam);
        }

        // GET: Exams/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exam = await _context.Exams
                .FirstOrDefaultAsync(m => m.ExamId == id);
            if (exam == null)
            {
                return NotFound();
            }

            return View(exam);
        }

        // POST: Exams/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var exam = await _context.Exams.FindAsync(id);
            _context.Exams.Remove(exam);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ExamExists(string id)
        {
            return _context.Exams.Any(e => e.ExamId == id);
        }











        public IActionResult Schedule(string examId)
        {

            var Terms = _context.Terms
        .OrderByDescending(s => s.StartDate)
        .ToList();

            var Sessions = _context.Sessions
        .OrderByDescending(s => s.StartDate)
        .ToList();

            ViewBag.Terms = new SelectList(Terms, "TermName", "TermName");


            ViewBag.Sessions = new SelectList(Sessions, "Name", "Name");



            var exam = _context.Exams.FirstOrDefault(e => e.ExamId == examId);
            if (exam == null) return NotFound();

            ViewBag.ExamId = examId;
            return View("Create"); // reuse Create view with scheduler
        }






    }
}
