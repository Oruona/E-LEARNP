using E_LEARNP.Data;
using E_LEARNP.Models;
using E_LEARNP.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace E_LEARNP.Controllers
{
    public class AssessmentPoliciesController : Controller
    {
        private readonly ELContext _context;

        public AssessmentPoliciesController(ELContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var policies = _context.AssessmentPolicies
                .Include(p => p.ExamTypes).ThenInclude(et => et.ExamType)
                .Include(p => p.CATypes).ThenInclude(ct => ct.CATitleDefinition)
                .ToList();

            return View(policies);
        }

        // … your Create
        // GET: AssessmentPolicies/Create
        public IActionResult Create()
        {
            var model = new AssessmentPolicyCreateViewModel
            {
                Terms = new SelectList(_context.Terms, "TermName", "TermName"),
                Sessions = new SelectList(_context.Sessions, "Name", "Name"),
                AvailableExamTypes = _context.ExamTypes.ToList(),
                AvailableCATitles = _context.CATitleDefinitions.ToList()
            };

            return View(model);
        }

        // POST: AssessmentPolicies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AssessmentPolicyCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var policy = new AssessmentPolicy
            {
                Term = model.Term,
                Session = model.Session,
                ExamTypes = model.SelectedExamTypes
                    .Select(id => new AssessmentPolicyExamType { ExamTypeId = id })
                    .ToList(),
                CATypes = model.SelectedCATitles
                    .Select(id => new AssessmentPolicyCAType { CATitleDefinitionId = id })
                    .ToList()
            };

            _context.AssessmentPolicies.Add(policy);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // GET: AssessmentPolicies/Edit/5
        public IActionResult Edit(int id)
        {
            var policy = _context.AssessmentPolicies
                .Include(p => p.ExamTypes).ThenInclude(et => et.ExamType)
                .Include(p => p.CATypes).ThenInclude(ct => ct.CATitleDefinition)
                .FirstOrDefault(p => p.Id == id);

            if (policy == null) return NotFound();

            var terms = _context.Terms
       .Select(t => new { t.Id, t.TermName })
       .ToList();
            var model = new AssessmentPolicyCreateViewModel
            {
                Term = policy.Term,
                Session = policy.Session,
                Terms = new SelectList(terms, "TermName", "TermName", policy.Term), // ✅
                Sessions = new SelectList(_context.Sessions, "Name", "Name", policy.Session),
                AvailableExamTypes = _context.ExamTypes.ToList(),
                AvailableCATitles = _context.CATitleDefinitions.ToList(),
                SelectedExamTypes = policy.ExamTypes.Select(e => e.ExamTypeId).ToList(),
                SelectedCATitles = policy.CATypes.Select(c => c.CATitleDefinitionId).ToList()
            };

            return View(model);
        }

        // POST: AssessmentPolicies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, AssessmentPolicyCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // repopulate dropdowns and lists if validation fails
                model.Terms = new SelectList(_context.Terms, "Name", "Name", model.Term);
                model.Sessions = new SelectList(_context.Sessions, "Name", "Name", model.Session);
                model.AvailableExamTypes = _context.ExamTypes.ToList();
                model.AvailableCATitles = _context.CATitleDefinitions.ToList();
                return View(model);
            }

            var policy = _context.AssessmentPolicies
                .Include(p => p.ExamTypes)
                .Include(p => p.CATypes)
                .FirstOrDefault(p => p.Id == id);

            if (policy == null) return NotFound();

            // update basic fields
            policy.Term = model.Term;
            policy.Session = model.Session;

            // reset exam types
            policy.ExamTypes.Clear();
            foreach (var examId in model.SelectedExamTypes)
            {
                policy.ExamTypes.Add(new AssessmentPolicyExamType { ExamTypeId = examId });
            }

            // reset CA titles
            policy.CATypes.Clear();
            foreach (var caId in model.SelectedCATitles)
            {
                policy.CATypes.Add(new AssessmentPolicyCAType { CATitleDefinitionId = caId });
            }

            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        // GET: AssessmentPolicies/Delete/5
        // GET: AssessmentPolicies/Delete/5
        public IActionResult Delete(int id)
        {
            var policy = _context.AssessmentPolicies
                .Include(p => p.ExamTypes).ThenInclude(et => et.ExamType)
                .Include(p => p.CATypes).ThenInclude(ct => ct.CATitleDefinition)
                .FirstOrDefault(p => p.Id == id);

            if (policy == null) return NotFound();

            return View(policy); // shows confirmation page
        }

        // POST: AssessmentPolicies/DeleteConfirmed/5
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var policy = _context.AssessmentPolicies.Find(id);
            if (policy == null) return NotFound();

            _context.AssessmentPolicies.Remove(policy);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // GET: AssessmentPolicies/Details/5
        public IActionResult Details(int id)
        {
            var policy = _context.AssessmentPolicies
                .Include(p => p.ExamTypes).ThenInclude(et => et.ExamType)
                .Include(p => p.CATypes).ThenInclude(ct => ct.CATitleDefinition)
                .FirstOrDefault(p => p.Id == id);

            if (policy == null) return NotFound();

            return View(policy);
        }
        [HttpPost]
        public IActionResult DeleteAjax(int id)
        {
            var policy = _context.AssessmentPolicies.Find(id);
            if (policy == null)
                return Json(new { success = false, message = "Policy not found" });

            _context.AssessmentPolicies.Remove(policy);
            _context.SaveChanges();

            return Json(new { success = true });
        }

    }
}


