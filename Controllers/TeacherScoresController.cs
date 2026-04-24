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
    public class TeacherScoresController : Controller
    {
        private readonly ELContext _context;
        private readonly WhatsAppService _whatsAppService;

        // ✅ FIXED: Single constructor with both dependencies
        public TeacherScoresController(ELContext context, WhatsAppService whatsAppService)
        {
            _context = context;
            _whatsAppService = whatsAppService;
        }

        // ✅ ✅ ALL YOUR EXISTING LOGIC BELOW (unchanged)

        public IActionResult BroadsheetForm1()
        {
            ViewBag.Classes = _context.Register_Students.Select(s => s.Class).Distinct().OrderBy(c => c).ToList();
            ViewBag.Terms = _context.Exams.Select(e => e.Term).Distinct().OrderBy(t => t).ToList();
            ViewBag.Sessions = _context.Exams.Select(e => e.Session).Distinct().OrderByDescending(s => s).ToList();
            ViewBag.students = _context.Register_Students
                .AsEnumerable()
                .OrderBy(r => r.FullName)
                .ToList();

            return View();
        }

        public IActionResult BroadsheetForm()
        {
            var classes = _context.Register_Students
                .Select(s => s.Class)
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            var terms = _context.Exams
                .Select(e => e.Term)
                .Distinct()
                .OrderBy(t => t)
                .ToList();

            var sessions = _context.Exams
                .Select(e => e.Session)
                .Distinct()
                .OrderByDescending(s => s)
                .ToList();

            ViewBag.Classes = classes;
            ViewBag.Terms = terms;
            ViewBag.Sessions = sessions;

            return View();
        }

        [HttpPost]
        public IActionResult HandleReportCardRequest(string className, string term, string session, List<int> studentIds, string actionType)
        {
            if (actionType == "single" && studentIds.Count == 1)
            {
                return RedirectToAction("ReportCard", new { studentId = studentIds[0], className, term, session });
            }

            if (actionType == "selected" && studentIds.Count > 0)
            {
                return RedirectToAction("SelectedReportCards", new { className, term, session, studentIds = string.Join(",", studentIds) });
            }

            if (actionType == "all")
            {
                return RedirectToAction("AllReportCards", new { className, term, session });
            }

            // ✅ NEW: WhatsApp option
            if (actionType == "whatsapp")
            {
                return RedirectToAction("SendResultsWhatsApp", new
                {
                    className,
                    term,
                    session,
                    studentIds = string.Join(",", studentIds)
                });
            }

            return BadRequest("Invalid selection or action.");
        }

        private List<string> GetSubjects(string className, string term, string session)
        {
            return _context.Scores
                .Where(e => e.ClassName == className && e.Term == term && e.Session == session)
                .Select(e => e.Subject)
                .Distinct()
                .ToList();
        }

        private BroadsheetFinalViewModel GenerateReportCards(List<int> studentIds, string className, string term, string session)
        {
            var subjects = GetSubjects(className, term, session);
            var students = _context.Register_Students.Where(s => studentIds.Contains(s.Id)).ToList();
            var allScores = _context.Scores
                .Where(s => studentIds.Contains(s.StudentId) && s.ClassName == className && s.Term == term && s.Session == session)
                .ToList();

            var reportCards = students.Select(student =>
            {
                var scores = allScores
                    .Where(s => s.StudentId == student.Id)
                    .GroupBy(s => s.Subject)
                    .ToDictionary(
                        g => g.Key,
                        g => (decimal?)g.OrderByDescending(s => s.SubmittedAt).First().UpdatedCBTScore
                    );

                return new BroadsheetRowViewModel
                {
                    StudentId = student.Id,
                    StudentName = student.FullName,
                    SubjectScores = scores
                };
            }).ToList();

            return new BroadsheetFinalViewModel
            {
                Scope = new BroadsheetScopeViewModel
                {
                    ClassName = className,
                    Term = term,
                    Session = session,
                    Subjects = subjects
                },
                Students = reportCards
            };
        }

        public IActionResult Broadsheet(string className, string term, string session)
        {
            // ✅ Fetch students in the class
            var students = _context.Register_Students
                .Where(s => s.Class == className)
                .ToList();

            // ✅ Fetch subjects attempted in this class/term/session
            var subjects = _context.Scores
                .Where(e => e.ClassName == className && e.Term == term && e.Session == session)
                .Select(e => e.Subject)
                .Distinct()
                .ToList();

            // ✅ Load assessment policy (exam types + CA titles)
            var policy = _context.AssessmentPolicies
                .Include(p => p.ExamTypes).ThenInclude(et => et.ExamType)
                .Include(p => p.CATypes).ThenInclude(ct => ct.CATitleDefinition)
                .FirstOrDefault(p => p.Term == term && p.Session == session);

            var examTypes = policy?.ExamTypes.Select(et => et.ExamType.Name).ToList() ?? new List<string>();
            var caTitles = policy?.CATypes.Select(ct => ct.CATitleDefinition.Title).ToList() ?? new List<string>();

            // ✅ Build broadsheet rows with FINAL computed scores
            var broadsheet = new BroadsheetFinalViewModel
            {
                Scope = new BroadsheetScopeViewModel
                {
                    ClassName = className,
                    Term = term,
                    Session = session,
                    Subjects = subjects
                },
                Students = students.Select(student =>
                {
                    // Compute final score for each subject
                    var subjectScores = subjects.ToDictionary(
                        subject => subject,
                        subject => (decimal?)ComputeFinalScore(
                            student.Id, subject, term, session, className, examTypes, caTitles
                        )
                    );

                    return new BroadsheetRowViewModel
                    {
                        StudentId = student.Id,
                        StudentName = student.FullName,
                        SubjectScores = subjectScores
                    };
                }).ToList()
            };

            // ✅ Rank students by total score (computed from SubjectScores)
            var rankedStudents = broadsheet.Students
                .OrderByDescending(s => s.TotalScore)
                .ToList();

            for (int i = 0; i < rankedStudents.Count; i++)
            {
                rankedStudents[i].Rank = i + 1;
            }

            broadsheet.Students = rankedStudents;

            return View(broadsheet);
        }







        private decimal ComputeCBTSubtotal(
    int studentId, string subject, string term, string session, string className, List<string> examTypes)
        {
            decimal subtotal = 0;

            foreach (var examTypeName in examTypes)
            {
                var score = _context.Scores
                    .Where(sc => sc.StudentId == studentId &&
                                 sc.Subject == subject &&
                                 sc.Term == term &&
                                 sc.Session == session &&
                                 sc.ClassName == className &&
                                 sc.ExamType == examTypeName)
                    .Select(sc => (decimal?)sc.UpdatedCBTScore)
                    .FirstOrDefault();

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

        private decimal ComputeCAContribution(
            int studentId, string subject, string term, string session, string className, List<string> caTitles)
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
                                 ca.CATitle == title)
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
            return ((caAverage) / 20) * (caWeight * 100);
        }

        private decimal ComputeFinalScore(
            int studentId, string subject, string term, string session, string className,
            List<string> examTypes, List<string> caTitles)
        {
            var cbtSubtotal = ComputeCBTSubtotal(studentId, subject, term, session, className, examTypes);
            var caContribution = ComputeCAContribution(studentId, subject, term, session, className, caTitles);
            return cbtSubtotal + caContribution;
        }











        public IActionResult ReportCard(int studentId, string className, string term, string session)
        {
            var student = _context.Register_Students.FirstOrDefault(s => s.Id == studentId);
            if (student == null) return NotFound();

            // ✅ Fetch subjects from Scores
            var subjects = _context.Scores
                .Where(e => e.ClassName == className && e.Term == term && e.Session == session)
                .Select(e => e.Subject)
                .Distinct()
                .ToList();

            // ✅ Load assessment policy (exam types + CA titles)
            var policy = _context.AssessmentPolicies
                .Include(p => p.ExamTypes).ThenInclude(et => et.ExamType)
                .Include(p => p.CATypes).ThenInclude(ct => ct.CATitleDefinition)
                .FirstOrDefault(p => p.Term == term && p.Session == session);

            var examTypes = policy?.ExamTypes.Select(et => et.ExamType.Name).ToList() ?? new List<string>();
            var caTitles = policy?.CATypes.Select(ct => ct.CATitleDefinition.Title).ToList() ?? new List<string>();

            // ✅ Compute final scores per subject
            var scores = subjects.ToDictionary(
                subject => subject,
                subject => (decimal?)ComputeFinalScore(student.Id, subject, term, session, className, examTypes, caTitles)
            );

            var reportCard = new BroadsheetRowViewModel
            {
                StudentId = student.Id,
                StudentName = student.FullName,
                SubjectScores = scores
            };

            var model = new BroadsheetFinalViewModel
            {
                Scope = new BroadsheetScopeViewModel
                {
                    ClassName = className,
                    Term = term,
                    Session = session,
                    Subjects = subjects
                },
                Students = new List<BroadsheetRowViewModel> { reportCard }
            };

            return View(model);
        }

        // Allow GET so RedirectToAction can reach it
        public IActionResult SelectedReportCards(string studentIds, int[] studentIdsArray, string className, string term, string session)
        {
            // ✅ Normalize IDs from either source
            var ids = new List<int>();

            if (!string.IsNullOrWhiteSpace(studentIds))
            {
                ids.AddRange(
                    studentIds
                        .Split(new[] { ',', ' ', ';', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => int.TryParse(s, out var id) ? id : (int?)null)
                        .Where(id => id.HasValue)
                        .Select(id => id.Value)
                );
            }

            if (studentIdsArray != null && studentIdsArray.Length > 0)
            {
                ids.AddRange(studentIdsArray);
            }

            ids = ids.Distinct().ToList();
            if (!ids.Any())
            {
                TempData["Error"] = "No students selected.";
                return RedirectToAction("BroadsheetForm1");
            }

            // ✅ Fetch subjects from Scores
            var subjects = _context.Scores
                .Where(e => e.ClassName == className && e.Term == term && e.Session == session)
                .Select(e => e.Subject)
                .Distinct()
                .ToList();

            // ✅ Load assessment policy
            var policy = _context.AssessmentPolicies
                .Include(p => p.ExamTypes).ThenInclude(et => et.ExamType)
                .Include(p => p.CATypes).ThenInclude(ct => ct.CATitleDefinition)
                .FirstOrDefault(p => p.Term == term && p.Session == session);

            var examTypes = policy?.ExamTypes.Select(et => et.ExamType.Name).ToList() ?? new List<string>();
            var caTitles = policy?.CATypes.Select(ct => ct.CATitleDefinition.Title).ToList() ?? new List<string>();

            // ✅ Fetch selected students
            var students = _context.Register_Students
                .Where(s => ids.Contains(s.Id))
                .ToList();

            // ✅ Build report cards with FINAL computed scores
            var reportCards = students.Select(student =>
            {
                var studentScores = subjects.ToDictionary(
                    subject => subject,
                    subject => (decimal?)ComputeFinalScore(
                        student.Id, subject, term, session, className, examTypes, caTitles
                    )
                );

                return new BroadsheetRowViewModel
                {
                    StudentId = student.Id,
                    StudentName = student.FullName,
                    SubjectScores = studentScores
                };
            }).ToList();

            // ✅ Rank students by total score
            var ranked = reportCards.OrderByDescending(s => s.TotalScore).ToList();
            for (int i = 0; i < ranked.Count; i++)
            {
                ranked[i].Rank = i + 1;
            }

            // ✅ Build final model
            var model = new BroadsheetFinalViewModel
            {
                Scope = new BroadsheetScopeViewModel
                {
                    ClassName = className,
                    Term = term,
                    Session = session,
                    Subjects = subjects
                },
                Students = ranked
            };

            return View("ReportCard", model);
        }


        public IActionResult AllReportCards(string className, string term, string session)
        {
            var students = _context.Register_Students
                .Where(s => s.Class == className)
                .ToList();

            // ✅ Fetch subjects from Scores
            var subjects = _context.Scores
                .Where(e => e.ClassName == className && e.Term == term && e.Session == session)
                .Select(e => e.Subject)
                .Distinct()
                .ToList();

            var policy = _context.AssessmentPolicies
                .Include(p => p.ExamTypes).ThenInclude(et => et.ExamType)
                .Include(p => p.CATypes).ThenInclude(ct => ct.CATitleDefinition)
                .FirstOrDefault(p => p.Term == term && p.Session == session);

            var examTypes = policy?.ExamTypes.Select(et => et.ExamType.Name).ToList() ?? new List<string>();
            var caTitles = policy?.CATypes.Select(ct => ct.CATitleDefinition.Title).ToList() ?? new List<string>();

            var reportCards = students.Select(student =>
            {
                var studentScores = subjects.ToDictionary(
                    subject => subject,
                    subject => (decimal?)ComputeFinalScore(student.Id, subject, term, session, className, examTypes, caTitles)
                );

                return new BroadsheetRowViewModel
                {
                    StudentId = student.Id,
                    StudentName = student.FullName,
                    SubjectScores = studentScores
                };
            }).ToList();

            // ✅ Rank based on computed totals
            var ranked = reportCards.OrderByDescending(s => s.TotalScore).ToList();
            for (int i = 0; i < ranked.Count; i++)
            {
                ranked[i].Rank = i + 1;
            }

            var model = new BroadsheetFinalViewModel
            {
                Scope = new BroadsheetScopeViewModel
                {
                    ClassName = className,
                    Term = term,
                    Session = session,
                    Subjects = subjects
                },
                Students = ranked
            };

            return View("ReportCard", model);
        }


        // ✅ ✅ ✅ NEW: WhatsApp Sending Action
        public async Task<IActionResult> SendResultsWhatsApp(string className, string term, string session, string studentIds)
        {
            var ids = studentIds.Split(',').Select(int.Parse).ToList();

            var students = await _context.Register_Students
                .Include(s => s.PhoneNumbers)
                .Include(s => s.School)
                .ThenInclude(sc => sc.Settings)
                .Where(s => ids.Contains(s.Id))
                .ToListAsync();

            var scores = await _context.Scores
                .Where(s => ids.Contains(s.StudentId) &&
                            s.ClassName == className &&
                            s.Term == term &&
                            s.Session == session)
                .ToListAsync();

            foreach (var student in students)
            {
                var settings = student.School.Settings;
                if (settings == null)
                    continue;

                var parentPhones = student.PhoneNumbers
                    .Where(p => !string.IsNullOrWhiteSpace(p.PhoneNumber))
                    .Select(p => p.PhoneNumber)
                    .ToList();

                if (!parentPhones.Any())
                    continue;

                var studentScores = scores
                    .Where(s => s.StudentId == student.Id)
                    .GroupBy(s => s.Subject)
                    .ToDictionary(
                        g => g.Key,
                        g => (decimal?)g.OrderByDescending(s => s.SubmittedAt).First().UpdatedCBTScore
                    );

                string message = BuildWhatsAppMessage(student, className, term, session, studentScores);

                foreach (var phone in parentPhones)
                {
                    await _whatsAppService.SendMessage(
                        settings.WhatsAppToken,
                        settings.WhatsAppPhoneNumberId,
                        phone,
                        message
                    );
                }
            }

            TempData["Success"] = "WhatsApp messages sent successfully.";
            return RedirectToAction("BroadsheetForm1");
        }

        // ✅ ✅ ✅ NEW: WhatsApp Message Builder
        private string BuildWhatsAppMessage(Register_Student student, string className, string term, string session, Dictionary<string, decimal?> scores)
        {
            var msg = $"*{student.School.Name}*\n";
            msg += $"Report Card for *{student.FullName}*\n";
            msg += $"Class: {className}\nTerm: {term}\nSession: {session}\n\n";

            foreach (var s in scores)
            {
                msg += $"{s.Key}: {s.Value}\n";
            }

            decimal total = scores.Values.Where(v => v.HasValue).Sum(v => v.Value);
            decimal avg = scores.Count > 0 ? total / scores.Count : 0;

            msg += $"\nTotal: {total}\n";
            msg += $"Average: {avg:F2}\n";
            msg += "\nThank you.";

            return msg;
        }
    }
}
