using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using E_LEARNP.Models; // assuming ExamType and CATitleDefinition live here

namespace E_LEARNP.Models.ViewModel

{
    public class AssessmentPolicyCreateViewModel
    {
        // Primary key for Edit scenarios
        public int Id { get; set; }

        // Selected values from the form
        public string Term { get; set; }
        public string Session { get; set; }

        // Dropdown lists for term/session selection
        public SelectList Terms { get; set; }
        public SelectList Sessions { get; set; }

        // Lists for checkboxes
        public List<ExamType> AvailableExamTypes { get; set; } = new List<ExamType>();
        public List<CATitleDefinition> AvailableCATitles { get; set; } = new List<CATitleDefinition>();

        // IDs of selected items (posted back from the form)
        public List<int> SelectedExamTypes { get; set; } = new List<int>();
        public List<int> SelectedCATitles { get; set; } = new List<int>();
    }
}

