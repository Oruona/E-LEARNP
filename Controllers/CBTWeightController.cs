using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using E_LEARNP.Data;
using E_LEARNP.Models;
using System.Text.Json;

using E_LEARNP.Models.ViewModel;


namespace E_LEARNP.Controllers
{
    public class CBTWeightController : Controller
    {
        private readonly ELContext _context;

        public CBTWeightController(ELContext context)
        {
            _context = context;
        }

        // GET: CBTWeight
        public IActionResult Index()
        {
            var configs = _context.CBTWeightConfigs
                .Include(c => c.Term)
                .ThenInclude(t => t.Session)
                .OrderBy(c => c.Term.TermName)
                .ThenBy(c => c.Term.Session.Name)
                .ThenBy(c => c.ExamType)
                .ToList();

            return View(configs);
        }

        public IActionResult Create()
        {
            LoadDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CBTWeightConfig config)
        {
            if (ModelState.IsValid)
            {
                _context.CBTWeightConfigs.Add(config);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            LoadDropdowns(config.TermId, config.ExamType.Name);
            return View(config);
        }

        public IActionResult Edit(int id)
        {
            var config = _context.CBTWeightConfigs.Find(id);
            if (config == null)
            {
                return NotFound();
            }

            LoadDropdowns(config.TermId, config.ExamType.Name);
            return View(config);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CBTWeightConfig config)
        {
            if (ModelState.IsValid)
            {
                _context.CBTWeightConfigs.Update(config);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            LoadDropdowns(config.TermId, config.ExamType.Name);
            return View(config);
        }

        public IActionResult Delete(int id)
        {
            var config = _context.CBTWeightConfigs.Find(id);
            if (config == null)
            {
                return NotFound();
            }

            _context.CBTWeightConfigs.Remove(config);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        private void LoadDropdowns(int? termId = null, string selectedExamType = null)
        {
            ViewBag.Terms = new SelectList(
                _context.Terms.Include(t => t.Session)
                    .OrderBy(t => t.StartDate)
                    .Select(t => new
                    {
                        t.Id,
                        Display = $"{t.TermName} ({t.Session.Name})"
                    }),
                "Id", "Display", termId);

            ViewBag.ExamTypes = new SelectList(
                _context.ExamTypes.OrderBy(e => e.Name),
                "Name", "Name", selectedExamType);
        }

    }
}