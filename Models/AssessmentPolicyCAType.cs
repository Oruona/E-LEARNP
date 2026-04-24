namespace E_LEARNP.Models
{
    public class AssessmentPolicyCAType
    {
        public int Id { get; set; }
        public int AssessmentPolicyId { get; set; }
        public AssessmentPolicy AssessmentPolicy { get; set; }

        public int CATitleDefinitionId { get; set; }
        public CATitleDefinition CATitleDefinition { get; set; }

        
    }
}
