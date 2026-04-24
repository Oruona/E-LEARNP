using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using E_LEARNP.Data;
using E_LEARNP.Models;
using E_LEARNP.Models.ViewModel;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.IO;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text.Json;
namespace E_LEARNP.Controllers
{
    [Authorize]
    public class StudentExamController : Controller
    {
        private readonly ELContext _context;
        public StudentExamController(ELContext context) { _context = context; }

        // Student dashboard: shows available exams & any active attempts
        public IActionResult Index()
        {
            var studentId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var exams = _context.Exams
     .Include(e => e.ScheduledQuestions)
     .Select(e => new Exam
     {
         ExamId = e.ExamId,
         Subject = e.Subject,
         Class = e.Class,
         Session = e.Session,
         Term = e.Term,
         ExamType = e.ExamType,
         StartDate = e.StartDate,
         EndDate = e.EndDate,
         Teacher = e.Teacher,
         StartTime = e.StartTime,
         DurationInMinutes = e.DurationInMinutes,
         IsFinalized = e.IsFinalized,
         ScheduledQuestions = e.ScheduledQuestions
     })
     .OrderBy(e => e.Subject ?? "")
     .ToList();





            var activeAttempts = _context.ExamAttempts
                .Where(a => a.StudentId == studentId && !a.IsCompleted && a.EndTime > DateTime.UtcNow)
                .ToList();

            var vm = new StudentExamIndexViewModel
            {
                FullName = User.Identity.Name,
                Class = User.Claims.FirstOrDefault(c => c.Type == "Class")?.Value ?? "",
                Exams = exams,
                ActiveAttempts = activeAttempts
            };

            return View(vm);
        }

        // Start or resume exam: creates attempt if none exists; returns model containing attempt info
        [HttpGet]
        // Load exam
        public IActionResult ViewByExam(string examId)
        {
            var studentId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var exam = _context.Exams.FirstOrDefault(e => e.ExamId == examId);
            if (exam == null) return NotFound();
            var watZone = TimeZoneInfo.FindSystemTimeZoneById("W. Central Africa Standard Time");
            var startTimeWat = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, watZone);
            var endTimeWat = startTimeWat.AddMinutes(exam.DurationInMinutes);

            //var attempt = _context.ExamAttempts
            //    .FirstOrDefault(a => a.ExamId == examId && a.StudentId == studentId);
            var attempt = _context.ExamAttempts
     .FirstOrDefault(a => a.ExamId == examId && a.StudentId == studentId);

            if (attempt != null)
            {
                attempt.EndTime = endTimeWat;
            }
            else
            {

                var student = _context.Register_Students.FirstOrDefault(s => s.Id == studentId);
                attempt = new ExamAttempt
                {
                    ExamId = examId,
                    Exam = exam, // ✅ preload navigation
                    StudentId = studentId,
                    Student = student, // ✅ preload navigation
                    StartTime = startTimeWat,
                    EndTime = endTimeWat,
                    SavedAnswersJson = "{}",
                    IsCompleted = false
                };

                _context.ExamAttempts.Add(attempt);
                _context.SaveChanges();
            }

            var scheduled = _context.ScheduledQuestions
      .Where(q => q.ExamId == examId)
      .ToList();  // force query execution first

            var questions = scheduled
                .Select(q => new ViewQuestion
                {
                    Id = q.Id,
                    Question = q.Question ?? string.Empty,
                    Options = string.IsNullOrEmpty(q.Options)
                        ? Array.Empty<string>()
                        : q.Options.Split('☀', StringSplitOptions.RemoveEmptyEntries)
                })
                .ToList();


            
            var endTimeUtcMs = new DateTimeOffset(attempt.EndTime.ToUniversalTime()).ToUnixTimeMilliseconds();
            ViewBag.EndTimeMs = endTimeUtcMs;

            var StartTimeUtcMs = new DateTimeOffset(startTimeWat.ToUniversalTime()).ToUnixTimeMilliseconds();
            ViewBag.EndTimeMs = endTimeUtcMs;
            ViewBag.StartTime = StartTimeUtcMs;


            var vm = new ViewByExamViewModel
            {
                ExamId = exam.ExamId,
                AttemptId = attempt.AttemptId,
                EndTimeUtc = attempt.EndTime,
                Questions = questions,
                SavedAnswersJson = attempt.SavedAnswersJson
            };
            return View(vm);
        }

        // AutoSave
        [HttpPost]
        public IActionResult AutoSaveAnswers([FromBody] SaveAnswersDto dto)
        {
            var attempt = _context.ExamAttempts.FirstOrDefault(a => a.AttemptId == dto.AttemptId);
            if (attempt == null) return NotFound();

            attempt.SavedAnswersJson = dto.AnswersJson;
            _context.SaveChanges();
            return Ok();
        }

        // Final Submit
        
        [HttpPost]
        public IActionResult SubmitAnswers([FromBody] SaveAnswersDto dto)
        {
            var attempt = _context.ExamAttempts
                .Include(a => a.Exam)
                .ThenInclude(e => e.ScheduledQuestions)
                .FirstOrDefault(a => a.AttemptId == dto.AttemptId);

            if (attempt == null) return NotFound();

            attempt.SavedAnswersJson = dto.AnswersJson;
            attempt.IsCompleted = true;
            var subject = attempt.Exam.Subject;
            var term = attempt.Exam.Term;
            var Session = attempt.Exam.Session;
            var student = _context.Register_Students.FirstOrDefault(s => s.Id == attempt.StudentId);
            var clss = student?.Class ?? "Unknown";
            var ExamType = attempt.Exam.ExamType;
            // Parse submitted answers
            var submittedAnswers = JsonSerializer.Deserialize<Dictionary<string, string>>(dto.AnswersJson);

            int score = 0;
            int total = attempt.Exam.ScheduledQuestions.Count;

            foreach (var question in attempt.Exam.ScheduledQuestions)
            {
                var qid = question.Id.ToString();
                if (submittedAnswers.TryGetValue(qid, out var selected))
                {
                    if (selected.Trim().Equals(question.Answer?.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        score++;
                    }
                }
            }

            // Save score
            var result = new Score
            {
                StudentId = attempt.StudentId,
                ExamId = attempt.ExamId,
                AttemptId = attempt.AttemptId,
                TotalQuestions = total.ToString(),
                CorrectAnswers = score,
                Subject = attempt.Exam.Subject,
                Term = term,
                SubmittedAt = DateTime.UtcNow,
                Session=Session,
                ClassName=clss,
                ExamType=ExamType
            };

            _context.Scores.Add(result);
            _context.SaveChanges();

            return Ok(new { message = "Submitted successfully", score = score, total = total });


        }


        public IActionResult Results()
        {
            var studentId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);

            var results = _context.Scores
                .Include(s => s.Exam)
                .Where(s => s.StudentId == studentId)
                .OrderByDescending(s => s.SubmittedAt)
                .ToList();

            return View(results);
        }

    }
}
