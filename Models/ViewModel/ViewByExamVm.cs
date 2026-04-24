using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E_LEARNP.Models.ViewModel
{
    public class ViewByExamVm
    {
        public string ExamId { get; set; }
        public int AttemptId { get; set; }
        public DateTime EndTimeUtc { get; set; }             // server authoritative end time for this attempt
        public string SavedAnswersJson { get; set; }         // stored JSON for resume

        public List<QuestionVm> Questions { get; set; } = new List<QuestionVm>();

    }
}
