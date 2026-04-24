namespace E_LEARNP.Models
{
    public class TeacherSubject
    {
        public int Id { get; set; }
        public int TeacherId { get; set; } // Link to Teacher.Id
        public string Subject { get; set; }
        public string ClassName { get; set; }  // e.g. "JSS1", "SS2"
    }
}
