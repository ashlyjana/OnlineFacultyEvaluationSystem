namespace OnlineFacultyEvaluationSystem.Models
{
    public class Evaluation
    {
        public int Id { get; set; }

        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; } = null!;

        public int SubjectId { get; set; }
        public Subject Subject { get; set; } = null!;

        public DateTime DateEvaluated { get; set; } = DateTime.Now;

        public List<EvaluationItem> Items { get; set; } = new();
    }
    public class EvaluationItem
    {
        public int Id { get; set; }
        public int EvaluationId { get; set; }
        public Evaluation Evaluation { get; set; } = null!;
        public int QuestionnaireId { get; set; }
        public Questionnaire Questionnaire { get; set; } = null!;
        public int Rating { get; set; }
    }
}
