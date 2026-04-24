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
    public class ScheduledQuestionsController : Controller
    {
        private readonly ELContext _context;

        public ScheduledQuestionsController(ELContext context)
        {
            _context = context;
        }

        // GET: ScheduledQuestions
        public async Task<IActionResult> Index()
        {
            var eLContext = _context.ScheduledQuestions.Include(s => s.Exam);
            return View(await eLContext.ToListAsync());
        }

        // GET: ScheduledQuestions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var scheduledQuestion = await _context.ScheduledQuestions
                .Include(s => s.Exam)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (scheduledQuestion == null)
            {
                return NotFound();
            }

            return View(scheduledQuestion);
        }

        // GET: ScheduledQuestions/Create
        public IActionResult Create()
        {
            ViewData["ExamId"] = new SelectList(_context.Exams, "ExamId", "ExamId");
            return View();
        }

        public IActionResult EditScheduledQuestions(string examId)
        {
            ViewBag.ExamId = examId;
            var questions = _context.ScheduledQuestions
            .Where(q => q.ExamId == examId)
            .ToList();

        return View(questions); // Pass to view
        }
        [HttpGet]
        public IActionResult GetScheduledQuestion(int id)
        {
            var sq = _context.ScheduledQuestions.FirstOrDefault(x => x.Id == id);
            if (sq == null)
                return NotFound();

            return Json(new
            {
                id = sq.Id,
                question = sq.Question,
                options = sq.Options,
                answer = sq.Answer
            });
        }

        [HttpPost]
        public IActionResult UpdateScheduledQuestion(ScheduledQuestion model)
        {
            var sq = _context.ScheduledQuestions.FirstOrDefault(x => x.Id == model.Id);
            if (sq == null)
                return NotFound();

            sq.Question = model.Question;
            sq.Options = model.Options;
            sq.Answer = model.Answer;

            _context.SaveChanges();
            return Ok();
        }



        public IActionResult ViewByExam(string examId)
        {
            ViewBag.ExamId = examId;
            return View();
        }
        [HttpGet]
        public JsonResult GetByExamId(string examId)
        {
            var questions = _context.ScheduledQuestions
                .Where(q => q.ExamId == examId)
                .Select(q => new {
                    question = q.Question,
                    options = q.Options, // can be string like "A,B,C,D" or an array
                    answer = q.Answer
                }).ToList();

            return Json(questions);
        }



        // POST: ScheduledQuestions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,QuestionId,ExamId,Question,Options,Answer")] ScheduledQuestion scheduledQuestion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(scheduledQuestion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ExamId"] = new SelectList(_context.Exams, "ExamId", "ExamId", scheduledQuestion.ExamId);
            return View(scheduledQuestion);
        }

        // GET: ScheduledQuestions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var scheduledQuestion = await _context.ScheduledQuestions.FindAsync(id);
            if (scheduledQuestion == null)
            {
                return NotFound();
            }
            ViewData["ExamId"] = new SelectList(_context.Exams, "ExamId", "ExamId", scheduledQuestion.ExamId);
            return View(scheduledQuestion);
        }





        [HttpPost]
        public IActionResult Add([FromForm] ScheduledQuestion model)
        {
            if (model == null)
                return BadRequest("Scheduled question is null.");

            _context.ScheduledQuestions.Add(model);
            _context.SaveChanges();

            return Ok();
        }

        [HttpPost]
        public IActionResult RemoveQ([FromForm] ScheduledQuestion model)
        {
            var scheduled = _context.ScheduledQuestions
        .FirstOrDefault(q => q.ExamId == model.ExamId && q.QuestionId == model.QuestionId);

            if (scheduled == null) return NotFound();

            _context.ScheduledQuestions.Remove(scheduled);
            _context.SaveChanges();

            return Ok("🗑️ Removed");
        }
        // POST: ScheduledQuestions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,QuestionId,ExamId,Question,Options,Answer")] ScheduledQuestion scheduledQuestion)
        {
            if (id != scheduledQuestion.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(scheduledQuestion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ScheduledQuestionExists(scheduledQuestion.Id))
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
            ViewData["ExamId"] = new SelectList(_context.Exams, "ExamId", "ExamId", scheduledQuestion.ExamId);
            return View(scheduledQuestion);
        }

        // GET: ScheduledQuestions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var scheduledQuestion = await _context.ScheduledQuestions
                .Include(s => s.Exam)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (scheduledQuestion == null)
            {
                return NotFound();
            }

            return View(scheduledQuestion);
        }

        // POST: ScheduledQuestions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var scheduledQuestion = await _context.ScheduledQuestions.FindAsync(id);
            _context.ScheduledQuestions.Remove(scheduledQuestion);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ScheduledQuestionExists(int id)
        {
            return _context.ScheduledQuestions.Any(e => e.Id == id);
        }
    }
}
