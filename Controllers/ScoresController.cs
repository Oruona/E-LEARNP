using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using E_LEARNP.Data;
using E_LEARNP.Models;
using E_LEARNP.Models.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;


namespace E_LEARNP.Controllers
{
    public class ScoresController : Controller
    {



        private readonly ELContext _context;

        public ScoresController(ELContext context)
        {
            _context = context;
        }



        // GET: ScoresController
        public ActionResult Index()
        {
            return View();
        }


        public IActionResult EnterEssayScores(string examId)
        {
            var scores = _context.Scores
                .Include(s => s.Student)
                .Where(s => s.ExamId == examId)
                .ToList()
                .GroupBy(s => s.StudentId)
                .Select(g => new EssayScoreViewModel
                {
                    StudentId = g.Key,
                    StudentName = g.First().Student.FullName,
                    CBTScore = g.Max(s => s.CorrectAnswers),
                    UpdatedCBTScore = g.Max(s => s.UpdatedCBTScore) // ✅ Use saved value
        })
                .ToList();

            ViewBag.ExamId = examId;
            return View(scores);
        }




        
        [HttpPost]
        public IActionResult SaveEssayScores(string ExamId, List<int> StudentIds, List<decimal?> EssayScores)
        {
            for (int i = 0; i < StudentIds.Count; i++)
            {
                if (EssayScores.Count <= i || EssayScores[i] == null)
                    continue;
                var student = _context.Register_Students.FirstOrDefault(s => s.Id == StudentIds[i]);
                var score = _context.Scores.FirstOrDefault(s => s.ExamId == ExamId && s.StudentId == StudentIds[i]);
                if (score != null)
                {
                    score.EssayScore = EssayScores[i].Value;
                    score.UpdatedCBTScore = score.CorrectAnswers + EssayScores[i].Value;
                    score.ClassName = student.Class; // e.g., "SS2Sapphire1"
                }
            }

            _context.SaveChanges();

            var exam = _context.Exams.FirstOrDefault(e => e.ExamId == ExamId);
            if (exam == null)
            {
                TempData["Error"] = "Exam not found.";
                return RedirectToAction("Index", "Dashboard");
            }
            // Detach tracked entities to force fresh reload
            foreach (var entry in _context.ChangeTracker.Entries())
            {
                entry.State = EntityState.Detached;
            }

            var model = new ExamDashboardViewModel
            {
                Term = exam.Term,
                Session = exam.Session,
                Subject = exam.Subject,
                ClassName = exam.Class,
                ExamIds = new List<string> { ExamId }
            };

            return View("~/Views/Teachers/ExamDashboard.cshtml", model);
        }


        public IActionResult ViewScores(string examId)
        {
            var scores = _context.Scores
     .Include(s => s.Student)
     .Where(s => s.ExamId == examId)
     .ToList() // ✅ forces client-side evaluation
     .GroupBy(s => s.StudentId)
     .Select(g => new ScoreViewModel
     {
         StudentName = g.First().Student.FullName,
         CBTScore = g.Max(s => s.CorrectAnswers),
         EssayScore = g.Max(s => s.EssayScore),
         UpdatedCBTScore = g.Max(s => s.UpdatedCBTScore)
     })
     .ToList();

            ViewBag.ExamId = examId;
            return View(scores);
        }







        // GET: ScoresController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ScoresController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ScoresController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ScoresController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ScoresController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ScoresController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ScoresController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
