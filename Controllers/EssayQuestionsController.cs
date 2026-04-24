using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using E_LEARNP.Data;
using E_LEARNP.Models;
using Newtonsoft.Json;

namespace E_LEARNP.Controllers
{
    public class EssayQuestionsController : Controller
    {
        private readonly ELContext _context;

        public EssayQuestionsController(ELContext context)
        {
            _context = context;
        }

        [HttpGet]

public IActionResult CreateQuestion()
        {
            // Return an empty EssayQuestion model to the view
            var model = new EssayQuestion();
            return View(model); // loads CreateQuestion.cshtml
        }




        public IActionResult CreateQuestion([FromBody] EssayQuestion model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Content))
                return BadRequest("Invalid question");

            // At this stage ExamId is null, since questions are created before exams
            _context.EssayQuestions.Add(model);
            _context.SaveChanges();

            return Ok(new { success = true, questionId = model.EssayQuestionId });
        }

        public IActionResult Index()
        {
            var exams = _context.EssayExams
         .Include(e => e.EssayQuestions) // eager load questions if needed
         .ToList();

            return View(exams);
        }

        [HttpGet]
        public IActionResult QuestionList()
        {
            var questions = _context.EssayQuestions
                .Where(q => q.ExamRefId == null) // only unassigned questions
                .ToList();

            return View(questions);
        }

        [HttpPost]
        public IActionResult AssignQuestionsToExam(List<int> selectedQuestionIds)
        {
            if (selectedQuestionIds == null || !selectedQuestionIds.Any())
            {
                TempData["Error"] = "Please select at least one question.";
                return RedirectToAction("QuestionList");
            }

            // Pass selected IDs to CreateExam view
            TempData["SelectedQuestionIds"] = string.Join(",", selectedQuestionIds);
            return RedirectToAction("CreateExam");
        }


        [HttpGet]
        public IActionResult CreateExam()
        {
            // Load all questions not yet assigned to an exam
            var availableQuestions = _context.EssayQuestions
                .Where(q => q.ExamRefId == null)
                .ToList();

            // Pass to ViewBag or a strongly typed ViewModel
            ViewBag.AvailableQuestions = availableQuestions;

            return View();
        }








        [HttpPost]
        public IActionResult CreateExam(EssayExam model, List<int> selectedQuestionIds)
        {
            model.ExamId = GenerateExamId(model);
            _context.EssayExams.Add(model);
            _context.SaveChanges();

            var questions = _context.EssayQuestions
                .Where(q => selectedQuestionIds.Contains(q.EssayQuestionId))
                .ToList();

            foreach (var q in questions)
            {
                q.ExamRefId = model.Id; // now link to exam
            }

            _context.SaveChanges();

            return RedirectToAction("Details", new { id = model.Id });
        }

        private string GenerateExamId(EssayExam model)
        {
            // Example: PHY-20251210-XYZ
            var prefix = model.Subject?.Substring(0, 3).ToUpper() ?? "GEN";
            var datePart = DateTime.Now.ToString("yyyyMMdd");
            var randomPart = Guid.NewGuid().ToString().Substring(0, 4).ToUpper();

            return $"{prefix}-{datePart}-{randomPart}";
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            // Load exam with its related essay questions
            var exam = _context.EssayExams
                .Include(e => e.EssayQuestions)
                .FirstOrDefault(e => e.Id == id);

            if (exam == null)
            {
                return NotFound();
            }

            return View(exam);
        }


    }
}
