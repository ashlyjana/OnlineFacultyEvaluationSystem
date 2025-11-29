namespace OnlineFacultyEvaluationSystem.Models
{
    public class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; } = "";
        // Add this property to fix CS1061
        public List<Evaluation> Evaluations { get; set; } = new();
    }
}
