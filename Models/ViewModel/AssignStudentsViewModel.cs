using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace E_LEARNP.Models.ViewModel
{
    public class AssignStudentsViewModel
    {
        public int FormId { get; set; }   // Selected Form ID
        public List<SelectListItem> Forms { get; set; } = new List<SelectListItem>();

        // Students from Register_Student base table
        public List<StudentItem> Students { get; set; } = new List<StudentItem>();



    }
}
