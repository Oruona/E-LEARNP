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
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using E_LEARNP.Models.ViewModel;
using ClosedXML.Excel;


public class StudentController : Controller
{
    private readonly ELContext _context;

    public StudentController(ELContext context)
    {
        _context = context;
    }

    // GET: Assign Students to Form
    public IActionResult Assign()
    {
        var vm = new AssignStudentsViewModel
        {
            Forms = _context.Forms
                .Select(f => new SelectListItem { Value = f.Id.ToString(), Text = f.Name })
                .ToList(),

            Students = _context.Register_Students
                .Select(s => new StudentItem
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    BaseClass = s.Class,
                    Assigned = false
                })
                .ToList()
        };

        return View(vm);
    }

    [HttpPost]
    public IActionResult AssignStudentsToForm(int formId, List<int> studentIds, string session)
    {
        var now = DateTime.Now;

        foreach (var studentId in studentIds)
        {
            // Get current active history
            var currentRecord = _context.StudentFormHistories
                .FirstOrDefault(sf => sf.StudentId == studentId && sf.ToDate == null);

            // Skip if already assigned to this form
            if (currentRecord != null && currentRecord.FormId == formId)
                continue;

            // Close previous assignment
            if (currentRecord != null)
                currentRecord.ToDate = now;

            // Create new assignment
            var newHistory = new StudentFormHistory
            {
                StudentId = studentId,
                FormId = formId,
                FromDate = now,
                ToDate = null,
                Session = session
            };
            _context.StudentFormHistories.Add(newHistory);

            // Update Register_Student.Class to reflect current form
            var student = _context.Register_Students.Find(studentId);
            var form = _context.Forms.Find(formId);
            if (student != null && form != null)
            {
                student.Class = form.Name;         // e.g. "JSS2 Ruby2"
                student.BaseClass = form.BaseClass; // optional: "JSS2"
                student.ArmTag = form.Tag;          // optional: "Ruby2"
            }
        }

        _context.SaveChanges();
        return Json(new { success = true });
    }

    public IActionResult PromotionDashboard(string session)
    {
        var forms = _context.Forms.ToList();
        var histories = _context.StudentFormHistories
            .Include(h => h.Student)
            .Include(h => h.Form)
            .Where(h => h.Session == session)
            .ToList();

        var vm = new PromotionDashboardViewModel
        {
            Session = session,
            Forms = forms.Select(f => new FormSummary
            {
                FormName = f.Name,
                BaseClass = f.BaseClass,
                Tag = f.Tag,
                Students = histories
                    .Where(h => h.FormId == f.Id && h.ToDate == null)
                    .Select(h => new StudentSummary
                    {
                        StudentId = h.StudentId,
                        FullName = h.Student.FullName,
                        PreviousForm = GetPreviousForm(h.StudentId, session),
                        FromDate = h.FromDate
                    }).ToList()
            }).ToList()
        };

        return View(vm);
    }

    private string GetPreviousForm(int studentId, string currentSession)
    {
        var previous = _context.StudentFormHistories
            .Include(h => h.Form)
            .Where(h => h.StudentId == studentId && h.Session != currentSession)
            .OrderByDescending(h => h.FromDate)
            .FirstOrDefault();

        return previous?.Form?.Name ?? "New Entry";
    }

    // GET: Export to Excel
    public IActionResult ExportToExcel()
    {
        var questions = _context.Questns.ToList();

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Questions");

        worksheet.Cell(1, 1).Value = "Subject";
        worksheet.Cell(1, 2).Value = "Class";
        worksheet.Cell(1, 3).Value = "Term";
        worksheet.Cell(1, 4).Value = "Session";
        worksheet.Cell(1, 5).Value = "Question";
        worksheet.Cell(1, 6).Value = "Options";
        worksheet.Cell(1, 7).Value = "Answer";

        for (int i = 0; i < questions.Count; i++)
        {
            var q = questions[i];
            worksheet.Cell(i + 2, 1).Value = q.Subject;
            worksheet.Cell(i + 2, 2).Value = q.Class;
            worksheet.Cell(i + 2, 3).Value = q.Term;
            worksheet.Cell(i + 2, 4).Value = q.Session;
            worksheet.Cell(i + 2, 5).Value = q.Question;
            worksheet.Cell(i + 2, 6).Value = q.optns;
            worksheet.Cell(i + 2, 7).Value = q.Answer;
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        stream.Position = 0;

        return File(stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "QuestionBank.xlsx");
    }

    public IActionResult ClassRoster(string className)
    {
        var students = _context.Register_Students
    .Where(r => r.Class == className)
    .AsEnumerable() // switch to in-memory LINQ
    .OrderBy(r => r.FullName)
    .ToList();


        ViewBag.ClassName = className;
        return View(students);
    }

}
