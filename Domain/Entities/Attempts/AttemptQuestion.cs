using exam_system.Domain.Entities.Questions;

namespace exam_system.Domain.Entities.Attempts
{
    public class AttemptQuestion
    {
        public Guid AttemptId { get; set; }

        public Guid QuestionId { get; set; }

        public string Text { get; set; } = null!;

        public string? Explanation { get; set; }

        public int OrderIndex { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public QuizAttempt Attempt { get; set; } = null!;

        public Question Question { get; set; } = null!;

        public ICollection<AttemptQuestionOption> AttemptQuestionOptions { get; set; }
            = new List<AttemptQuestionOption>();

        public AttemptAnswer? AttemptAnswer { get; set; }
    }
}
