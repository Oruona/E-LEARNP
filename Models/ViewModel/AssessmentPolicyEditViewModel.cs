using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace E_LEARNP.Models.ViewModel
{
    public class AssessmentPolicyEditViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }   // Human-readable name
        public string Term { get; set; }   // e.g. "First Term"
        public string Session { get; set; } // e.g. "2025/2026"

        // ✅ Dropdowns
        public SelectList Terms { get; set; }
        public SelectList Sessions { get; set; }

        // ✅ Exam Types
        public List<ExamType> AvailableExamTypes { get; set; } = new List<ExamType>();
        public List<int> SelectedExamTypes { get; set; } = new List<int>();

        // ✅ CA Titles
        public List<CATitleDefinition> AvailableCATitles { get; set; } = new List<CATitleDefinition>();
        public List<int> SelectedCATitles { get; set; } = new List<int>();




    }
}
