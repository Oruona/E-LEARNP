using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Models
{
    public class Form
    {
        public int Id { get; set; }
        public string Name { get; set; }   // Jss1Jasper1
        public string BaseClass { get; set; } // e.g. Jss1
        public string Tag { get; set; }    // e.g. Jasper1
        public int? FormTeacherId { get; set; }

        // Navigation
        public ICollection<StudentFormHistory> StudentFormHistories { get; set; } = new List<StudentFormHistory>();
    }
}
