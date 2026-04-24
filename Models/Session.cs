using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Models
{
    public class Session
    {

        public int Id { get; set; }
        public string Name { get; set; } // e.g. "2024/2025"
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public ICollection<Term> Terms { get; set; } = new List<Term>();




    }
}
