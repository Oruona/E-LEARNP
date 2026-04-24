using System;

namespace E_LEARNP.Models
{
    public class BroadsheetSubmission
    {
        public int Id { get; set; }

        public string Subject { get; set; }
        public string Term { get; set; }
        public string Session { get; set; }
        public string ClassName { get; set; }

        public DateTime SubmittedAt { get; set; }
        public string SubmittedBy { get; set; }


    }
}
