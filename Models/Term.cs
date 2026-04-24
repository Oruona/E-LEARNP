using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Models
{
    public class Term
    {
        public int Id { get; set; }
        public string TermName { get; set; } // e.g. "First Term"
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int SessionId { get; set; }
        public Session Session { get; set; }
        public ICollection<CBTWeightConfig> WeightConfigs { get; set; }
        //public ICollection<CBTComponent> CBTComponents { get; set; } = new List<CBTComponent>();
        public ICollection<Exam>Exams{ get; set; } = new List<Exam>();
        public bool IsActive { get; set; } // marks current term/session
        public decimal CAWeight { get; set; }
    }

}
