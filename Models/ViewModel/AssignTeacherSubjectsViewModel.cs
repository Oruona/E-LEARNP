using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace E_LEARNP.Models.ViewModel
{
    public class AssignTeacherSubjectsViewModel
    {
        public List<SelectListItem> Teachers { get; set; }
        public List<SelectListItem> Subjects { get; set; }

    }
}
