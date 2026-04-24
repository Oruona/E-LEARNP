using E_LEARNP.Data;
using E_LEARNP.Models;
using E_LEARNP.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Controllers
{
    public class TermsController : Controller
    {
        private readonly ELContext _context;

        public TermsController(ELContext context)
        {
            _context = context;
        }

        // GET: Terms
        //public async Task<IActionResult> Index()
        //{
        //    var eLContext = _context.Terms.Include(t => t.Session);
        //    return View(await eLContext.ToListAsync());
        //}
        public IActionResult ConfigureWeights(int id)
        {
            var term = _context.Terms.Include(t => t.Session).FirstOrDefault(t => t.Id == id);
            if (term == null) return NotFound();

            var examTypes = _context.ExamTypes.ToList();
            var existing = _context.CBTWeightConfigs.Where(c => c.TermId == id).ToList();

            var vm = new ConfigureTermWeightsViewModel
            {
                TermId = term.Id,
                TermName = term.TermName,
                SessionName = term.Session?.Name,
                Items = examTypes.Select(et => new CBTWeightConfigViewModel
                {
                    ExamTypeId = et.Id,
                    ExamTypeName = et.Name,
                    Weight = existing.FirstOrDefault(c => c.ExamTypeId == et.Id)?.Weight ?? 0m
                }).ToList()
            };

            return View(vm);
        }

        // POST: Terms/ConfigureWeights
        [HttpPost]
        [ValidateAntiForgeryToken]
       
        public IActionResult ConfigureWeights(int termId, ConfigureTermWeightsViewModel model)
        {
            var totalCBT = model.Items.Sum(i => i.Weight);

            if (totalCBT > 1.0m)
            {
                ModelState.AddModelError("", "Total CBT weights cannot exceed 1.0");
                return View(model);
            }

            foreach (var item in model.Items)
            {
                var config = _context.CBTWeightConfigs
                    .FirstOrDefault(c => c.TermId == termId && c.ExamTypeId == item.ExamTypeId);

                if (config == null)
                {
                    _context.CBTWeightConfigs.Add(new CBTWeightConfig
                    {
                        TermId = termId,
                        ExamTypeId = item.ExamTypeId,
                        Weight = item.Weight
                    });
                }
                else
                {
                    config.Weight = item.Weight;
                }
            }

            var term = _context.Terms.FirstOrDefault(t => t.Id == termId);
            if (term != null)
            {
                term.CAWeight = 1.0m - totalCBT;
                _context.Entry(term).State = EntityState.Modified; // ✅ force EF to persist
            }

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // Index overview
        public IActionResult Index()
        {
            var sessions = _context.Sessions
                .Include(s => s.Terms)
                    .ThenInclude(t => t.WeightConfigs)
                        .ThenInclude(w => w.ExamType)
                .ToList();

            return View(sessions);
        }























        // GET: Terms/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var term = await _context.Terms
                .Include(t => t.Session)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (term == null)
            {
                return NotFound();
            }

            return View(term);
        }

        // GET: Terms/Create
        public IActionResult Create()
        {
            ViewData["SessionId"] = new SelectList(_context.Sessions, "Id", "Id");
            return View();
        }

        // POST: Terms/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TermName,StartDate,EndDate,SessionId")] Term term)
        {
            bool exists = _context.Terms.Any(t => t.SessionId ==term.SessionId && t.TermName == term.TermName);
            if (exists)
            {
                ModelState.AddModelError("", $"The term '{term.TermName}' already exists in this session.");
                return View();
            } else if (ModelState.IsValid) { }

            if (ModelState.IsValid)
            {
                _context.Add(term);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["SessionId"] = new SelectList(_context.Sessions, "Id", "Id", term.SessionId);
            return View(term);
        }

        // GET: Terms/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var term = await _context.Terms.FindAsync(id);
            if (term == null)
            {
                return NotFound();
            }
            ViewData["SessionId"] = new SelectList(_context.Sessions, "Id", "Id", term.SessionId);
            return View(term);
        }

        // POST: Terms/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TermName,StartDate,EndDate,SessionId")] Term term)
        {
            if (id != term.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(term);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TermExists(term.Id))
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
            ViewData["SessionId"] = new SelectList(_context.Sessions, "Id", "Id", term.SessionId);
            return View(term);
        }

        // GET: Terms/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var term = await _context.Terms
                .Include(t => t.Session)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (term == null)
            {
                return NotFound();
            }

            return View(term);
        }

        // POST: Terms/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var term = await _context.Terms.FindAsync(id);
            _context.Terms.Remove(term);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TermExists(int id)
        {
            return _context.Terms.Any(e => e.Id == id);
        }
    }
}
