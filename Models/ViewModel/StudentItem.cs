using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Models.ViewModel
{
    public class StudentItem
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string BaseClass { get; set; } // <- Jss1, SS1, etc.
        public bool Assigned { get; set; } // To show checked/unchecked


    }
}
