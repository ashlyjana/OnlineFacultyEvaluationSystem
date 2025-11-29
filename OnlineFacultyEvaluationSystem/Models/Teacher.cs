namespace OnlineFacultyEvaluationSystem.Models
{
    public class Teacher
    {
        public int TeacherId { get; set; }
        public string FullName { get; set; } = "";
        public string Department { get; set; } = "";
        public int SubjectId { get; set; }
        public Subject Subject { get; set; } = null!;
        // Add this property to fix CS1061
        public List<Evaluation> Evaluations { get; set; } = new();  
    }

}
