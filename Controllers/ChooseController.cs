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
    public class ChooseController : Controller
    {
        private readonly ELContext _context;

        public ChooseController(ELContext context)
        {
            _context = context;
        }




        // GET: Choose
        public ActionResult Index()
        {
            return View();
        }

        // GET: Choose/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Choose/Create
        public ActionResult Create()
        {
            return View();
        }

        [HttpGet]
public JsonResult GetFilterOptions()
{
   
        var subjects = _context.Exams
                .Where(e => !string.IsNullOrWhiteSpace(e.Subject))
            .Select(e => e.Subject)
            .Distinct()
            .OrderBy(s => s)
            .ToList();

        var classes = _context.Exams
                .Where(e => !string.IsNullOrWhiteSpace(e.Class))
            .Select(e => e.Class)
            .Distinct()
            .OrderBy(c => c)
            .ToList();

        var sessions = _context.Exams
  .Where(e => !string.IsNullOrWhiteSpace(e.Session))
                        .Select(e => e.Session)
.Distinct()
            .OrderBy(s => s)
            .ToList();

        var terms = _context.Exams
                .Where(e => !string.IsNullOrWhiteSpace(e.Term))
            .Select(e => e.Term)
            .Distinct()
            .OrderBy(t => t)
            .ToList();

            var examtype = _context.Exams
           .Where(e => !string.IsNullOrWhiteSpace(e.ExamType))
           .Select(e => e.ExamType)
           .Distinct()
           .OrderBy(t => t)
           .ToList();

            var result = new
        {
            Subjects = subjects,
            Classes = classes,
            Sessions = sessions,
            Terms = terms,
            ExamType=examtype
        };

        return Json(result);
    
    
}








        // POST: Choose/Create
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




        [HttpPost]
        public IActionResult GetExamsByFilters(Select model)
        {

    //        var termId = _context.Terms
    //.Where(t => t.TermName == model.Term)
    //.Select(t => t.Id)
    //.FirstOrDefault();

            var exams = _context.Exams
                .Where(e =>
                    (string.IsNullOrEmpty(model.Subject) || e.Subject.Trim() == model.Subject.Trim()) &&
                    (string.IsNullOrEmpty(model.Class) || e.Class.Trim() == model.Class.Trim()) &&
                    (string.IsNullOrEmpty(model.Session) || e.Session.Trim() == model.Session.Trim()) &&
                    (string.IsNullOrEmpty(model.Term) || e.Term.Trim() == model.Term.Trim()) &&
                    (string.IsNullOrEmpty(model.ExamType) || e.ExamType.Trim() == model.ExamType.Trim())
                )
                .Select(e => e.ExamId)
                .ToList();


            return Json(exams);
        }


        [HttpGet]
        public JsonResult GetQuestionsByExamId(string examId)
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






























        // GET: Choose/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Choose/Edit/5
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

        // GET: Choose/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Choose/Delete/5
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
