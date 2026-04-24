using System.Collections.Generic;

namespace E_LEARNP.Models
{
    public class AssessmentPolicy
    {
        public int Id { get; set; }
        public string Name { get; set; } // Human-readable name
        public string Term { get; set; }
        public string Session { get; set; }

        public ICollection<AssessmentPolicyExamType> ExamTypes { get; set; }
        public ICollection<AssessmentPolicyCAType> CATypes { get; set; }
    }
}
