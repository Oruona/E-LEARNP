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
    public class CATitleDefinitionsController : Controller
    {
        private readonly ELContext _context;

        public CATitleDefinitionsController(ELContext context)
        {
            _context = context;
        }

        // GET: CATitleDefinitions
        public async Task<IActionResult> Index()
        {
            return View(await _context.CATitleDefinitions.ToListAsync());
        }

        // GET: CATitleDefinitions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cATitleDefinition = await _context.CATitleDefinitions
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cATitleDefinition == null)
            {
                return NotFound();
            }

            return View(cATitleDefinition);
        }

        // GET: CATitleDefinitions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CATitleDefinitions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Term,Session,Title")] CATitleDefinition cATitleDefinition)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cATitleDefinition);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cATitleDefinition);
        }

        // GET: CATitleDefinitions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cATitleDefinition = await _context.CATitleDefinitions.FindAsync(id);
            if (cATitleDefinition == null)
            {
                return NotFound();
            }
            return View(cATitleDefinition);
        }

        // POST: CATitleDefinitions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Term,Session,Title")] CATitleDefinition cATitleDefinition)
        {
            if (id != cATitleDefinition.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cATitleDefinition);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CATitleDefinitionExists(cATitleDefinition.Id))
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
            return View(cATitleDefinition);
        }

        // GET: CATitleDefinitions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cATitleDefinition = await _context.CATitleDefinitions
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cATitleDefinition == null)
            {
                return NotFound();
            }

            return View(cATitleDefinition);
        }

        // POST: CATitleDefinitions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cATitleDefinition = await _context.CATitleDefinitions.FindAsync(id);
            _context.CATitleDefinitions.Remove(cATitleDefinition);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CATitleDefinitionExists(int id)
        {
            return _context.CATitleDefinitions.Any(e => e.Id == id);
        }
    }
}
