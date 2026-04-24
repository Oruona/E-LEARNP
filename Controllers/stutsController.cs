using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using E_LEARNP.Data;
using E_LEARNP.Models;
using Microsoft.AspNetCore.Http;
namespace E_LEARNP.Controllers
{
    public class stutsController : Controller
    {

       


        private readonly ELContext _context;

        public stutsController(ELContext context)
        {
            _context = context;
        }

        // GET: stuts
        public async Task<IActionResult> Index()
        {
            return View(await _context.stuts.ToListAsync());
        }

        // GET: stuts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stut = await _context.stuts
                .FirstOrDefaultAsync(m => m.Id == id);
            if (stut == null)
            {
                return NotFound();
            }

            return View(stut);
        }

        // GET: stuts/Create
        public IActionResult Create()
        {
            var clss = "Jss3";

            var subs = from gq in _context.Register_Students where gq.Class == clss select new { gq.LastName, gq.FirstMidName };
            // //ViewBag.Ids = new SelectList(subs.Distinct(), "Id", "LastName");
            // subs.ToList();

            List<string> fullNames = new List<string>();

            foreach (var Fname in subs)
            {
                fullNames.Add(Fname.LastName + " " + Fname.FirstMidName);
            }

            ViewBag.Categories = new SelectList(fullNames);
           
            //var namez = _context.Register_Students
            //               .Where(o => o.Class == clss)
            //               .Select(u => new { FullName = u.LastName + " " + u.FirstMidName })
            //               .ToList();
            //ViewBag.Categories = new SelectList(namez);

            return View();
        }

        // POST: stuts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Id,Name,Class,Department,Subject,Score,ExamtypeD,Session,Term")] IFormCollection form, stut stut)
        {
            if (ModelState.IsValid)
            {
                //var clss = "Jss3";

                //var subs = from gq in _context.Register_Students where gq.Class == clss select new { gq.LastName, gq.FirstMidName };
                //// //ViewBag.Ids = new SelectList(subs.Distinct(), "Id", "LastName");
                //// subs.ToList();

                //List<string> fullNames = new List<string>();

                //foreach (var Fname in subs)
                //{
                //    fullNames.Add(Fname.LastName + " " + Fname.FirstMidName);
                //}

                //ViewBag.Categories = new SelectList(fullNames);
                //int selectedId1 = Convert.ToInt32(form["selectedCategory"]);
                //string selectedText1 = ((SelectList)ViewBag.Categories).FirstOrDefault(c => c.Value == selectedId1.ToString())?.Text;
                //stut.Name = selectedText1;
                string selectedtext = form["selectedCategory"];
                stut.Name = selectedtext;
                _context.Add(stut);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(stut);
        }

        // GET: stuts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stut = await _context.stuts.FindAsync(id);
            if (stut == null)
            {
                return NotFound();
            }
            return View(stut);
        }

        // POST: stuts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Class,Department,Subject,Score,ExamtypeD,Session,Term")] stut stut)
        {
            if (id != stut.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(stut);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!stutExists(stut.Id))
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
            return View(stut);
        }

        // GET: stuts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stut = await _context.stuts
                .FirstOrDefaultAsync(m => m.Id == id);
            if (stut == null)
            {
                return NotFound();
            }

            return View(stut);
        }

        // POST: stuts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var stut = await _context.stuts.FindAsync(id);
            _context.stuts.Remove(stut);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool stutExists(int id)
        {
            return _context.stuts.Any(e => e.Id == id);
        }
    }
}
