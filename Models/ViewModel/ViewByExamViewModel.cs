using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Models.ViewModel
{
    public class ViewByExamViewModel
    {
        // The Exam Id (string, because your Exam.cs uses string)
        public string ExamId { get; set; }

        // The Attempt Id (int or string, depending on your ExamAttempt PK)
        public int AttemptId { get; set; }

        // The per-student end time (UTC)
        public DateTime EndTimeUtc { get; set; }

        // List of scheduled questions
        public List<ViewQuestion> Questions { get; set; } = new List<ViewQuestion>();

        // Previously saved answers (for resume)
        public string SavedAnswersJson { get; set; }

    }
}
