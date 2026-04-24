using System.Collections.Generic;

namespace E_LEARNP.Models.ViewModel
{
    public class BroadsheetFinalViewModel
    {
        public BroadsheetScopeViewModel Scope { get; set; }
        public List<BroadsheetRowViewModel> Students { get; set; } = new List<BroadsheetRowViewModel>();
        public List<string> Subjects { get; set; }
        public List<StudentScoreRow> Studentss { get; set; }
    }

}
