namespace E_LEARNP.Models
{
    public class AssessmentPolicyExamType
    {
        public int Id { get; set; }
        public int AssessmentPolicyId { get; set; }
        public AssessmentPolicy AssessmentPolicy { get; set; }

        public int ExamTypeId { get; set; }
        public ExamType ExamType { get; set; }

    }
}
