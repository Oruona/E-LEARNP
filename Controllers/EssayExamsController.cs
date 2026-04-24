using E_LEARNP.Data;
using E_LEARNP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

public class EssayExamsController : Controller
{
    private readonly ELContext _context;

    public EssayExamsController(ELContext context)
    {
        _context = context;
    }

    // GET: EssayExams
    public IActionResult Index()
    {
        var exams = _context.EssayExams
            .Include(e => e.EssayQuestions) // eager load questions count
            .ToList();

        return View(exams);
    }

    // GET: EssayExams/Details/5
    public IActionResult Details(int id)
    {
        var exam = _context.EssayExams
            .Include(e => e.EssayQuestions)
            .FirstOrDefault(e => e.Id == id);

        if (exam == null)
        {
            return NotFound();
        }

        return View(exam);
    }

    // GET: EssayExams/Create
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

    // POST: EssayExams/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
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
            q.ExamRefId = model.Id; // link questions to exam
        }

        _context.SaveChanges();

        return RedirectToAction("Details", new { id = model.Id });
    }

    // GET: EssayExams/Edit/5
    public IActionResult Edit(int id)
    {
        var exam = _context.EssayExams.Find(id);
        if (exam == null)
        {
            return NotFound();
        }
        return View(exam);
    }

    // GET: EssayExams/Delete/5
    public IActionResult Delete(int id)
    {
        var exam = _context.EssayExams.Find(id);
        if (exam == null)
        {
            return NotFound();
        }
        return View(exam);
    }

    // POST: EssayExams/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var exam = _context.EssayExams
            .Include(e => e.EssayQuestions)
            .FirstOrDefault(e => e.Id == id);

        if (exam != null)
        {
            _context.EssayExams.Remove(exam);
            _context.SaveChanges();
        }

        return RedirectToAction(nameof(Index));
    }

    // Helper to generate ExamId string
    private string GenerateExamId(EssayExam exam)
    {
        return $"CAL-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}";
    }
}
