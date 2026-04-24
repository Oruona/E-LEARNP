using E_LEARNP.Data;
using E_LEARNP.Models;
using E_LEARNP.Models.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace E_LEARNP.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ELContext _context;

        public AdminController(ELContext context)
        {
            _context = context;
        }

        public IActionResult Index() => View();

        // 🔹 Session Management
        public IActionResult Sessions()
        {
            var sessions = _context.Sessions.OrderByDescending(s => s.StartDate).ToList();
            return View(sessions);
        }

        public IActionResult TermsBySession(int sessionId)
        {
            var terms = _context.Terms
                .Where(t => t.SessionId == sessionId)
                .OrderBy(t => t.StartDate)
                .ToList();

            return View(terms);
        }

        // 🔹 Weight Configuration
        public IActionResult WeightDashboard()
        {
            var configs = _context.TermSessionWeightConfigs.OrderByDescending(c => c.Session).ToList();
            var viewModel = new WeightDashboardViewModel { Configs = configs };
            return View(viewModel);
        }

        [HttpPost]
        public IActionResult SaveTermSessionWeight(TermSessionWeightConfig config)
        {
            if (config.CBTWeight + config.CAWeight != 1.0m)
            {
                ModelState.AddModelError("", "CBT and CA weights must sum to 1.0");
                return RedirectToAction("WeightDashboard");
            }

            var existing = _context.TermSessionWeightConfigs.FirstOrDefault(w =>
                w.Term == config.Term && w.Session == config.Session);

            if (existing != null)
            {
                existing.CBTWeight = config.CBTWeight;
                existing.CAWeight = config.CAWeight;
            }
            else
            {
                _context.TermSessionWeightConfigs.Add(config);
            }

            _context.SaveChanges();
            return RedirectToAction("WeightDashboard");
        }

        public IActionResult EditWeight(int id)
        {
            var config = _context.TermSessionWeightConfigs.Find(id);
            if (config == null) return NotFound();
            return View(config);
        }

        [HttpPost]
        public IActionResult UpdateWeight(TermSessionWeightConfig config)
        {
            if (config.CBTWeight + config.CAWeight != 1.0m)
            {
                ModelState.AddModelError("", "CBT and CA weights must sum to 1.0");
                return View("EditWeight", config);
            }

            _context.TermSessionWeightConfigs.Update(config);
            _context.SaveChanges();
            return RedirectToAction("WeightDashboard");
        }

        // 🔹 Final Score Dashboard
        public IActionResult FinalScoreDashboard(string term = null, string session = null, string subject = null, string className = null)
        {
            var weight = _context.TermSessionWeightConfigs
                .FirstOrDefault(w => w.Term == term && w.Session == session);

            ViewBag.Terms = _context.TermSessionWeightConfigs.Select(w => w.Term).Distinct().ToList();
            ViewBag.Sessions = _context.TermSessionWeightConfigs.Select(w => w.Session).Distinct().ToList();
            ViewBag.Weight = weight;
            ViewBag.Subject = subject;
            ViewBag.ClassName = className;

            List<ScorePreviewViewModel> preview = new List<ScorePreviewViewModel>();

            if (!string.IsNullOrEmpty(subject) && !string.IsNullOrEmpty(className) && weight != null)
            {
                var scores = _context.Scores
                    .Where(s => s.ClassName == className && s.Term == term && s.Session == session && s.Subject == subject)
                    .ToList();

                var grouped = scores.GroupBy(s => s.StudentId);

                foreach (var group in grouped)
                {
                    var student = _context.Register_Students.FirstOrDefault(s => s.Id == group.Key);
                    var scoreDetail = new ScoreDetail
                    {
                        CBTScore = group.FirstOrDefault(s => s.ExamType == "EXAM")?.UpdatedCBTScore,
                        CAScores = group
                            .Where(s => s.ExamType != null)
                            .GroupBy(s => s.ExamType)
                            .ToDictionary(
                                g => g.Key,
                                g => (decimal?)g.OrderByDescending(x => x.SubmittedAt).First().UpdatedCBTScore
                            )
                    };

                    preview.Add(new ScorePreviewViewModel
                    {
                        StudentName = student?.FullName ?? $"ID {group.Key}",
                        FinalScore = scoreDetail.ComputeFinal(weight.CBTWeight, weight.CAWeight)
                    });
                }
            }

            ViewBag.Preview = preview;
            return View();
        }

        [HttpPost]
        public IActionResult TriggerFinalScoreUpdate(string subject, string className, string term, string session)
        {
            var weights = _context.TermSessionWeightConfigs
                .FirstOrDefault(w => w.Term == term && w.Session == session);

            if (weights == null)
            {
                TempData["Message"] = "Weight configuration not found.";
                return RedirectToAction("FinalScoreDashboard", new { term, session, subject, className });
            }

            var scores = _context.Scores
                .Where(s => s.ClassName == className && s.Term == term && s.Session == session && s.Subject == subject)
                .ToList();

            var groupedByStudent = scores.GroupBy(s => s.StudentId);

            foreach (var group in groupedByStudent)
            {
                var scoreDetail = new ScoreDetail
                {
                    CBTScore = group.FirstOrDefault(s => s.ExamType == "EXAM")?.UpdatedCBTScore,
                    CAScores = group
                        .Where(s => !string.IsNullOrWhiteSpace(s.ExamType))
                        .GroupBy(s => s.ExamType.Trim())
                        .ToDictionary(
                            g => g.Key,
                            g => (decimal?)g.OrderByDescending(x => x.SubmittedAt).First().UpdatedCBTScore
                        )
                };

                var final = scoreDetail.ComputeFinal(weights.CBTWeight, weights.CAWeight);

                foreach (var score in group)
                {
                    score.FinalScore = final;
                    score.SubmittedAt = DateTime.Now;
                    score.IsSubmittedToAdmin = true;
                }
            }

            _context.SaveChanges();
            TempData["Message"] = $"Final scores updated for {subject} - {className} ({term}, {session})";
            return RedirectToAction("FinalScoreDashboard", new { term, session, subject, className });
        }

        // 🔓 Unlock Scores
        [HttpPost]
        public IActionResult UnlockScores(string subject, string className, string term, string session)
        {
            var scores = _context.Scores
                .Where(s => s.ClassName == className && s.Term == term && s.Session == session && s.Subject == subject && s.IsSubmittedToAdmin)
                .ToList();

            foreach (var score in scores)
            {
                score.IsSubmittedToAdmin = false;
            }

            _context.SaveChanges();
            TempData["Message"] = $"Scores unlocked for {subject} - {className} ({term}, {session})";
            return RedirectToAction("FinalScoreDashboard", new { term, session, subject, className });
        }

        // 🔐 Admin Account Management
        public IActionResult ManageAdmins()
        {
            var admins = _context.Admins.ToList();
            return View(admins);
        }

        [HttpGet]
        public IActionResult CreateAdmin() => View();

        [HttpPost]
        public IActionResult CreateAdmin(Admin admin, string password)
        {
            if (ModelState.IsValid)
            {
                admin.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
                _context.Admins.Add(admin);
                _context.SaveChanges();
                return RedirectToAction("ManageAdmins");
            }
            return View(admin);
        }

        [HttpGet]
        public IActionResult EditAdmin(int id)
        {
            var admin = _context.Admins.Find(id);
            if (admin == null) return NotFound();
            return View(admin);
        }

        [HttpPost]
        public IActionResult EditAdmin(Admin updatedAdmin)
        {
            var admin = _context.Admins.Find(updatedAdmin.Id);
            if (admin == null) return NotFound();

            admin.FullName = updatedAdmin.FullName;
            admin.Username = updatedAdmin.Username;
            _context.Admins.Update(admin);
            _context.SaveChanges();

            return RedirectToAction("ManageAdmins");
        }

        public IActionResult DeleteAdmin(int id)
        {
            var admin = _context.Admins.Find(id);
            if (admin == null) return NotFound();

            _context.Admins.Remove(admin);
            _context.SaveChanges();
            return RedirectToAction("ManageAdmins");
        }
    }
}
