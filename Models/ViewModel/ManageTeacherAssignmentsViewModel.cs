using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace E_LEARNP.Models.ViewModel
{
    public class ManageTeacherAssignmentsViewModel
    {
        public List<SelectListItem> Teachers { get; set; }
        public List<SelectListItem> Subjects { get; set; }
        public List<TeacherAssignmentViewModel> Assignments { get; set; }
        public int? SelectedTeacherId { get; set; } // nullable

    }
}
