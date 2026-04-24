using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using E_LEARNP.Data;
using E_LEARNP.Models;
using E_LEARNP.Models.ViewModel;
using System.Linq;
using System.Collections.Generic;
using ClosedXML.Excel;
using System.IO;

public class TeacherAdminController : Controller
{
    private readonly ELContext _context;

    public TeacherAdminController(ELContext context)
    {
        _context = context;
    }

    // Unified view for managing assignments
    public IActionResult ManageAssignments()
    {
        var teachers = _context.Teachers
            .Select(t => new SelectListItem
            {
                Value = t.Id.ToString(),
                Text = t.FullName
            }).ToList();

        var classes = _context.Register_Students
            .Select(s => s.BaseClass)
            .Distinct()
            .OrderBy(c => c)
            .ToList();

        var subjects = _context.SubJects
            .Select(s => s.Subject)
            .Distinct()
            .OrderBy(s => s)
            .ToList();

        // Combine subject-class pairs
        var subjectClassPairs = (from subject in subjects
                                 from cls in classes
                                 select new SelectListItem
                                 {
                                     Value = $"{subject}|{cls}",
                                     Text = $"{subject} - {cls}"
                                 }).ToList();

        var assignments = _context.TeacherSubjects
     .Join(_context.Teachers,
           ts => ts.TeacherId,
           t => t.Id,
           (ts, t) => new TeacherAssignmentViewModel
           {
               TeacherId = t.Id,
               FullName = t.FullName,
               Subject = ts.Subject,
               ClassName = ts.ClassName
           })
     .AsEnumerable() // ✅ switch to in-memory LINQ
     .OrderBy(a => a.FullName)
     .ThenBy(a => a.ClassName)
     .ThenBy(a => a.Subject)
     .ToList();


        var selectedTeacherId = teachers.FirstOrDefault()?.Value != null
     ? int.Parse(teachers.First().Value)
     : 0;

        var vm = new ManageTeacherAssignmentsViewModel
        {
            Teachers = teachers,
            Subjects = subjectClassPairs,
            Assignments = assignments,
            SelectedTeacherId = selectedTeacherId
        };


        return View(vm);
    }

    // Assign subject-class pairs to a teacher
    [HttpPost]
    public IActionResult AssignSubjects(int SelectedTeacherId, List<string> selectedSubjectClassPairs)
    {
        var existing = _context.TeacherSubjects.Where(ts => ts.TeacherId == SelectedTeacherId);
        _context.TeacherSubjects.RemoveRange(existing);

        foreach (var pair in selectedSubjectClassPairs)
        {
            var parts = pair.Split('|');
            if (parts.Length == 2)
            {
                _context.TeacherSubjects.Add(new TeacherSubject
                {
                    TeacherId = SelectedTeacherId,
                    Subject = parts[0],
                    ClassName = parts[1]
                });
            }
        }

        _context.SaveChanges();
        return RedirectToAction("ManageAssignments");
    }

    // Reassign a subject-class from one teacher to another
    [HttpPost]
    public IActionResult ReassignSubject(int oldTeacherId, int newTeacherId, string subject, string className)
    {
        var existing = _context.TeacherSubjects
            .FirstOrDefault(ts => ts.TeacherId == oldTeacherId &&
                                  ts.Subject == subject &&
                                  ts.ClassName == className);

        if (existing != null)
        {
            existing.TeacherId = newTeacherId;
            _context.SaveChanges();
        }

        return RedirectToAction("ManageAssignments");
    }

    // Delete a subject-class assignment
    [HttpPost]
    public IActionResult DeleteAssignment(int teacherId, string subject, string className)
    {
        var assignment = _context.TeacherSubjects
            .FirstOrDefault(ts => ts.TeacherId == teacherId &&
                                  ts.Subject == subject &&
                                  ts.ClassName == className);

        if (assignment != null)
        {
            _context.TeacherSubjects.Remove(assignment);
            _context.SaveChanges();
        }

        return RedirectToAction("ManageAssignments");
    }

    // View all current assignments
    public IActionResult ViewTeacherAssignments()
    {
        var assignments = _context.TeacherSubjects
            .Join(_context.Teachers,
                  ts => ts.TeacherId,
                  t => t.Id,
                  (ts, t) => new TeacherAssignmentViewModel
                  {
                      TeacherId = t.Id,
                      FullName = t.FullName,
                      Subject = ts.Subject,
                      ClassName = ts.ClassName
                  })
            .OrderBy(a => a.FullName)
            .ThenBy(a => a.ClassName)
            .ThenBy(a => a.Subject)
            .ToList();

        return View(assignments);
    }

    // Export assignments to Excel
  
    
    
    
    
    
    
    
    
    
    
    
    [HttpPost]
    public IActionResult ExportAssignmentsToExcel()
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Assignments");

        worksheet.Cell(1, 1).Value = "Teacher ID";
        worksheet.Cell(1, 2).Value = "Full Name";
        worksheet.Cell(1, 3).Value = "Subject";
        worksheet.Cell(1, 4).Value = "Class";

        var assignments = _context.TeacherSubjects
            .Join(_context.Teachers,
                  ts => ts.TeacherId,
                  t => t.Id,
                  (ts, t) => new { t.Id, t.FullName, ts.Subject, ts.ClassName })
            .ToList();

        for (int i = 0; i < assignments.Count; i++)
        {
            worksheet.Cell(i + 2, 1).Value = assignments[i].Id;
            worksheet.Cell(i + 2, 2).Value = assignments[i].FullName;
            worksheet.Cell(i + 2, 3).Value = assignments[i].Subject;
            worksheet.Cell(i + 2, 4).Value = assignments[i].ClassName;
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        stream.Position = 0;

        return File(stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "TeacherAssignments.xlsx");
    }
}
