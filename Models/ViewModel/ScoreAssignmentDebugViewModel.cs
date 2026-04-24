using System.Collections.Generic;

namespace E_LEARNP.Models.ViewModel
{
    public class ScoreAssignmentDebugViewModel
    {
        public List<(string Subject, string ClassName)> TeacherAssignments { get; set; }
        public List<(string Subject, string ClassName, string Term, string Session, string ExamId)> Scores { get; set; }
    }

}
