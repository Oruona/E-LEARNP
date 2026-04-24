using E_LEARNP.Data;
using E_LEARNP.helpers;
using E_LEARNP.Models;
using E_LEARNP.Models.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace E_LEARNP.Controllers
{
   
    public class TeachersController : Controller
    {
       
        private readonly ELContext _context;

        public TeachersController(ELContext context)
        {
            _context = context;
        }


        [Authorize(Roles = "Teacher")]   // ✅ only teachers can access

       [HttpPost]
public IActionResult TeacherExams([FromBody] TermSession filters)
{
    var exams = _context.Scores
        .Where(s => s.Subject == filters.Subject && s.Term == filters.Term)
        .Select(s => s.ExamId)
        .Distinct()
        .ToList();

    var essayEntered = _context.Scores
        .Where(s => exams.Contains(s.ExamId) && s.EssayScore > 0)
        .GroupBy(s => s.ExamId)
        .Select(g => g.Key)
        .ToList();

    ViewBag.Exams = exams;
    ViewBag.EssayEntered = essayEntered;

    return PartialView("_ExamButtonsPartial");
}



        [HttpGet]
        public JsonResult GetFilterOptions()
        {


            var subjects = _context.Scores
      .Where(e => !string.IsNullOrWhiteSpace(e.Subject))
                .Select(e => e.Subject)
                .Distinct()
                .OrderBy(s => s)
                .ToList();

            var terms = _context.Scores
                    .Where(e => !string.IsNullOrWhiteSpace(e.Term))
                .Select(e => e.Term)
                .Distinct()
                .OrderBy(t => t)
                .ToList();


            var result = new
            {
               
                Subjects = subjects,
                Terms = terms
                
            };

            return Json(result);


        }

        public IActionResult SelectTermSession()
        {

            var sessions = _context.Scores
    .Select(s => s.Session)
    .Distinct()
    .OrderByDescending(s => s)
    .ToList();



            var Terms = _context.Scores
    .Select(s => s.Term)
    .Distinct()
    .OrderByDescending(s => s)
    .ToList();

            ViewBag.Sessions = new SelectList(sessions);
            ViewBag.Terms = new SelectList(Terms);
            return View();
        }





        public IActionResult ExamDashboard(string term, string session)
        {
            var username = User.Identity.Name;
            var teacher = _context.Teachers.FirstOrDefault(t => t.Username == username);



            if (teacher == null) return Unauthorized();

            // Get teacher's assigned subject-class pairs
            var teacherAssignments = _context.TeacherSubjects
                .Where(ts => ts.TeacherId == teacher.Id);

            // Join with Scores to get only relevant exam IDs
            var examIds = (from score in _context.Scores
                           from assign in teacherAssignments
                           where score.Term == term && score.Session == session &&
                                 score.Subject.Trim().ToLower() == assign.Subject.Trim().ToLower() &&
                                 score.ClassName.Trim().ToLower().StartsWith(assign.ClassName.Trim().ToLower())
                           select score.ExamId)
               .Distinct()
               .ToList();



            var model = new ExamDashboardViewModel
            {
                Term = term,
                Session = session,
                ExamIds = examIds
            };

            return View(model);
        }



        public IActionResult SubjectTermScores(
     string subject,
     string term,
     string session,
     string className,
     List<string> selectedExamIds)
        {
            // Get all CA titles
            var caTitles = _context.CATitleDefinitions
     .Where(def => def.Term == term &&
                   def.Session == session)
     .Select(def => def.Title)
     .Distinct()
     .ToList();


            // Materialize students first
            var studentEntities = _context.Register_Students
                .Where(s => s.Class == className)
                .ToList();

            // Build broadsheet rows
            var students = studentEntities.Select(s => new StudentExamScores
            {
                StudentId = s.Id,
                FullName = $"{s.LastName} {s.FirstMidName}",

                // ✅ Always pull CBT scores fresh from Scores table
                UpdatedCBTScores = selectedExamIds.ToDictionary(
                    examId => examId,
                    examId => _context.Scores
                        .Where(sc => sc.StudentId == s.Id &&
                                     sc.Subject == subject &&
                                     sc.Term == term &&
                                     sc.Session == session &&
                                     sc.ClassName == className &&
                                     sc.ExamId == examId)
                        .Select(sc => (decimal?)sc.UpdatedCBTScore)
                        .FirstOrDefault()
                ),

                // ✅ Always pull CA scores fresh from CAScores table
                CAs = caTitles.ToDictionary(
                    title => title,
                    title => _context.CAScores
                        .Where(ca => ca.StudentId == s.Id &&
                                     ca.Subject == subject &&
                                     ca.Term == term &&
                                     ca.Session == session &&
                                     ca.ClassName == className &&
                                     ca.CATitle == title)
                        .Select(ca => (decimal?)ca.Score)
                        .FirstOrDefault()
                )
            }).ToList();

            var viewModel = new DynamicExamScoreViewModel
            {
                Subject = subject,
                Term = term,
                Session = session,
                ClassName = className,
                SelectedExamIds = selectedExamIds,
                AllCATitles = caTitles,
                Students = students
            };

            return View(viewModel);
        }






        [HttpPost]
        public IActionResult SaveSubjectTermScores(
            string subject,
            string term,
            string session,
            string className,
            List<int> studentIds,
            Dictionary<int, Dictionary<string, decimal?>> CAs,
            List<string> selectedExamIds)
        {
            for (int i = 0; i < studentIds.Count; i++)
            {
                int studentId = studentIds[i];
                if (!CAs.ContainsKey(i)) continue; // ✅ use index i
                var studentCAs = CAs[i];

                foreach (var ca in studentCAs)
                {
                    var existing = _context.CAScores.FirstOrDefault(c =>
                        c.StudentId == studentId &&
                        c.Subject == subject &&
                        c.Term == term &&
                        c.Session == session &&
                        c.ClassName == className &&
                        c.CATitle == ca.Key);

                    if (existing != null)
                        existing.Score = ca.Value ?? 0;
                    else
                        _context.CAScores.Add(new CAScore
                        {
                            StudentId = studentId,
                            Subject = subject,
                            Term = term,
                            Session = session,
                            ClassName = className,
                            CATitle = ca.Key,
                            Score = ca.Value ?? 0
                        });
                }
            }

            _context.SaveChanges();
            TempData["Success"] = "CA scores saved successfully.";

            return RedirectToAction("SubjectTermScores", new
            {
                subject,
                term,
                session,
                className,
                selectedExamIds
            });
        }


        [HttpPost]
        public IActionResult SubmitToAdmin(
            string subject,
            string term,
            string session,
            string className,
            List<int> studentIds,
            Dictionary<int, Dictionary<string, decimal?>> CAs,
            List<string> selectedExamIds)
        {
            // ✅ Save CA scores
            foreach (var studentId in studentIds)
            {
                if (!CAs.ContainsKey(studentId)) continue;
                var studentCAs = CAs[studentId];

                foreach (var ca in studentCAs)
                {
                    var existing = _context.CAScores.FirstOrDefault(c =>
                        c.StudentId == studentId &&
                        c.Subject == subject &&
                        c.Term == term &&
                        c.Session == session &&
                        c.ClassName == className &&
                        c.CATitle == ca.Key);

                    if (existing != null)
                        existing.Score = ca.Value ?? 0;
                    else
                        _context.CAScores.Add(new CAScore
                        {
                            StudentId = studentId,
                            Subject = subject,
                            Term = term,
                            Session = session,
                            ClassName = className,
                            CATitle = ca.Key,
                            Score = ca.Value ?? 0
                        });
                }
            }

            _context.SaveChanges();

            // ✅ NEW: Mark broadsheet as submitted
            var submission = _context.BroadsheetSubmissions
                .FirstOrDefault(b => b.Subject == subject &&
                                     b.Term == term &&
                                     b.Session == session &&
                                     b.ClassName == className);

            if (submission == null)
            {
                _context.BroadsheetSubmissions.Add(new BroadsheetSubmission
                {
                    Subject = subject,
                    Term = term,
                    Session = session,
                    ClassName = className,
                    SubmittedAt = DateTime.UtcNow,
                    SubmittedBy = User.Identity?.Name
                });
            }
            else
            {
                submission.SubmittedAt = DateTime.UtcNow;
                submission.SubmittedBy = User.Identity?.Name;
            }

            _context.SaveChanges();

            TempData["Success"] = "Scores submitted to admin successfully.";

            // ✅ Redirect with selectedExamIds so CBTs stay visible
            return RedirectToAction("Broadsheet", "Teachers", new
            {
                subject,
                term,
                session,
                className,
                selectedExamIds
            });
        }










        public IActionResult Broadsheet(string subject, string term, string session, string className)
        {
            // ✅ Check if broadsheet is submitted
            bool isBroadsheetSubmitted = _context.BroadsheetSubmissions.Any(b =>
                b.Subject == subject &&
                b.Term == term &&
                b.Session == session &&
                b.ClassName == className);

            // ✅ Fetch policy with exam types and CA types
            var policy = _context.AssessmentPolicies
                .Include(p => p.ExamTypes).ThenInclude(et => et.ExamType)
                .Include(p => p.CATypes).ThenInclude(ct => ct.CATitleDefinition)
                .FirstOrDefault(p => p.Term == term && p.Session == session);

            if (policy == null)
            {
                return NotFound("No assessment policy defined for this term/session.");
            }

            // ✅ Exam types come from ExamType entity
            var examTypes = policy.ExamTypes
                .Select(et => et.ExamType.Name)
                .ToList();

            // ✅ CA titles come from CATitleDefinition entity
            var caTitles = policy.CATypes
                .Select(ct => ct.CATitleDefinition.Title)
                .ToList();

            // ✅ Fetch students
            var students = _context.Register_Students
                .Where(s => s.Class == className)
                .ToList();

            // ✅ Build broadsheet rows
            var broadsheetRows = students.Select(s => new StudentExamScores
            {
                StudentId = s.Id,
                FullName = $"{s.LastName} {s.FirstMidName}",

                // Exam scores (string comparison)
                UpdatedCBTScores = examTypes.ToDictionary(
                    examTypeName => examTypeName,
                    examTypeName => _context.Scores
                        .Where(sc => sc.StudentId == s.Id &&
                                     sc.Subject == subject &&
                                     sc.Term == term &&
                                     sc.Session == session &&
                                     sc.ClassName == className &&
                                     sc.ExamType == examTypeName) // ✅ string
                        .Select(sc => (decimal?)sc.UpdatedCBTScore)
                        .FirstOrDefault()
                ),

                // CA scores (string comparison)
                CAs = caTitles.ToDictionary(
                    title => title,
                    title => _context.CAScores
                        .Where(ca => ca.StudentId == s.Id &&
                                     ca.Subject == subject &&
                                     ca.Term == term &&
                                     ca.Session == session &&
                                     ca.ClassName == className &&
                                     ca.CATitle == title) // ✅ string
                        .Select(ca => (decimal?)ca.Score)
                        .FirstOrDefault()
                ),

                // Computed totals
                CBTSubtotal = ComputeCBTSubtotal(s.Id, subject, term, session, className, examTypes),
                CAContribution = ComputeCAContribution(s.Id, subject, term, session, className, caTitles),
                FinalScore = ComputeFinalScore(s.Id, subject, term, session, className, examTypes, caTitles),
                IsSubmitted = isBroadsheetSubmitted
            }).ToList();

            var viewModel = new DynamicExamScoreViewModel
            {
                Subject = subject,
                Term = term,
                Session = session,
                ClassName = className,
                SelectedExamIds = examTypes,
                AllCATitles = caTitles,
                Students = broadsheetRows
            };

            return View(viewModel);
        }







        // ✅ Compute weighted CBT subtotal
        private decimal ComputeCBTSubtotal(
            int studentId,
            string subject,
            string term,
            string session,
            string className,
            List<string> examTypes)
        {
            decimal subtotal = 0;

            foreach (var examTypeName in examTypes)
            {
                // ✅ Scores.ExamType is a string
                var score = _context.Scores
                    .Where(sc => sc.StudentId == studentId &&
                                 sc.Subject == subject &&
                                 sc.Term == term &&
                                 sc.Session == session &&
                                 sc.ClassName == className &&
                                 sc.ExamType == examTypeName)
                    .Select(sc => (decimal?)sc.UpdatedCBTScore)
                    .FirstOrDefault();

                // ✅ CBTWeightConfig joins to ExamType entity
                var weight = _context.CBTWeightConfigs
                    .Include(w => w.ExamType)
                    .Include(w => w.Term).ThenInclude(t => t.Session)
                    .Where(w => w.Term.TermName == term &&
                                w.Term.Session.Name == session &&
                                w.ExamType.Name == examTypeName)
                    .Select(w => (decimal?)w.Weight)
                    .FirstOrDefault();

                if (score.HasValue && weight.HasValue)
                    subtotal += score.Value * weight.Value;
            }

            return subtotal;
        }


        // ✅ Compute CA contribution (average × remaining weight)
        private decimal ComputeCAContribution(
    int studentId,
    string subject,
    string term,
    string session,
    string className,
    List<string> caTitles)
{
    decimal caTotal = 0;
    int count = 0;

    foreach (var title in caTitles)
    {
        var score = _context.CAScores
            .Where(ca => ca.StudentId == studentId &&
                         ca.Subject == subject &&
                         ca.Term == term &&
                         ca.Session == session &&
                         ca.ClassName == className &&
                         ca.CATitle == title) // ✅ string
            .Select(ca => (decimal?)ca.Score)
            .FirstOrDefault();

        if (score.HasValue)
        {
            caTotal += score.Value;
            count++;
        }
    }

    decimal caAverage = count > 0 ? caTotal / count : 0;

    var totalCBTWeight = _context.CBTWeightConfigs
        .Where(w => w.Term.TermName == term && w.Term.Session.Name == session)
        .Sum(w => w.Weight);

    decimal caWeight = 1 - totalCBTWeight;
    return ((caAverage)/20)  * (caWeight*100);
}

// ✅ Compute final score
private decimal ComputeFinalScore(
    int studentId,
    string subject,
    string term,
    string session,
    string className,
    List<string> examTypes,
    List<string> caTitles)
{
    var cbtSubtotal = ComputeCBTSubtotal(studentId, subject, term, session, className, examTypes);
    var caContribution = ComputeCAContribution(studentId, subject, term, session, className, caTitles);
    return cbtSubtotal + caContribution;
}






        public IActionResult Dashboard()
            {

            var teacher = User.Identity.Name;


        var exams = _context.Exams
            .Where(e => e.Teacher == teacher)
            .OrderBy(e => e.Subject)
            .ThenBy(e => e.Term)
            .ThenBy(e => e.ExamType)
            .ToList();

            ViewBag.exams = exams;
            return View();
            }
        

        // GET: Teachers
        public async Task<IActionResult> Index()
        {
            return View(await _context.Teachers.ToListAsync());
        }

        // GET: Teachers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var teacher = await _context.Teachers
                .FirstOrDefaultAsync(m => m.Id == id);
            if (teacher == null)
            {
                return NotFound();
            }

            return View(teacher);
        }

        // GET: Teachers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Teachers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,LastName,FirstMidName,Gender,Department,Image,Session,Term,Date,Username,PasswordHash")] Teacher teacher)
        {
            teacher.PasswordHash = BCrypt.Net.BCrypt.HashPassword(teacher.PasswordHash);
            if (ModelState.IsValid)
            {
                _context.Add(teacher);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(teacher);
        }

        // GET: Teachers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null)
            {
                return NotFound();
            }
            return View(teacher);
        }

        // POST: Teachers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,LastName,FirstMidName,Gender,Department,Image,Session,Term,Date,Username,PasswordHash")] Teacher teacher)
        {
            if (id != teacher.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                   
                    _context.Update(teacher);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TeacherExists(teacher.Id))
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
            return View(teacher);
        }

        // GET: Teachers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var teacher = await _context.Teachers
                .FirstOrDefaultAsync(m => m.Id == id);
            if (teacher == null)
            {
                return NotFound();
            }

            return View(teacher);
        }

        // POST: Teachers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            _context.Teachers.Remove(teacher);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TeacherExists(int id)
        {
            return _context.Teachers.Any(e => e.Id == id);
        }
        public IActionResult DebugScoreAssignments()
        {


            var term = "Ist Term";
            var session = "2025/2026";
            var userName = User.Identity.Name;
            var teacher = _context.Teachers.FirstOrDefault(t => t.Username == userName);
            if (teacher == null) return Unauthorized();

            var teacherAssignments = _context.TeacherSubjects
                .Where(ts => ts.TeacherId == teacher.Id)
                .Select(ts => new { ts.Subject, ts.ClassName })
                .ToList();

            var scores = _context.Scores
                .Where(s => s.Term == term && s.Session == session)
                .Select(s => new { s.Subject, s.ClassName, s.Term, s.Session, s.ExamId })
                .ToList();

            var model = new ScoreAssignmentDebugViewModel
            {
                TeacherAssignments = teacherAssignments
                    .Select(a => (a.Subject, a.ClassName))
                    .ToList(),

                Scores = scores
                    .Select(s => (s.Subject, s.ClassName, s.Term, s.Session, s.ExamId))
                    .ToList()
            };

            return View(model);
        }

    }
}
