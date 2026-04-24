namespace E_LEARNP.Models
{
    public class EssayQuestion
    {
        public int EssayQuestionId { get; set; }
        public int? ExamRefId { get; set; } // FK to EssayExam.Id
        public EssayExam Exam { get; set; }
        public string Content { get; set; } // TinyMCE HTML

    }
}
