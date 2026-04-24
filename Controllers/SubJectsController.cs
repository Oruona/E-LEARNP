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
    public class SubJectsController : Controller
    {
        private readonly ELContext _context;

        public SubJectsController(ELContext context)
        {
            _context = context;
        }

        // GET: SubJects
        public async Task<IActionResult> Index()
        {
            return View(await _context.SubJects.ToListAsync());
        }

        // GET: SubJects/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subJect = await _context.SubJects
                .FirstOrDefaultAsync(m => m.SubJectId == id);
            if (subJect == null)
            {
                return NotFound();
            }

            return View(subJect);
        }

        // GET: SubJects/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: SubJects/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SubJectId,Subject")] SubJect subJec)
        {
            if (ModelState.IsValid)
            {
                _context.Add(subJec);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(subJec);
        }

        // GET: SubJects/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subJect = await _context.SubJects.FindAsync(id);
            if (subJect == null)
            {
                return NotFound();
            }
            return View(subJect);
        }

        // POST: SubJects/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SubJectId,Subject")] SubJect subJect)
        {
            if (id != subJect.SubJectId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(subJect);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SubJectExists(subJect.SubJectId))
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
            return View(subJect);
        }

        // GET: SubJects/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subJect = await _context.SubJects
                .FirstOrDefaultAsync(m => m.SubJectId == id);
            if (subJect == null)
            {
                return NotFound();
            }

            return View(subJect);
        }

        // POST: SubJects/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var subJect = await _context.SubJects.FindAsync(id);
            _context.SubJects.Remove(subJect);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SubJectExists(int id)
        {
            return _context.SubJects.Any(e => e.SubJectId == id);
        }
    }
}
