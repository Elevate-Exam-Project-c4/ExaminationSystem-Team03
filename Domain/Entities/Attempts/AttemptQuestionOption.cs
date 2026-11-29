using exam_system.Domain.Entities.Questions;

namespace exam_system.Domain.Entities.Attempts
{
    public class AttemptQuestionOption
    {
        public Guid AttemptId { get; set; }

        public Guid QuestionId { get; set; }

        public Guid OptionId { get; set; }

        public string Text { get; set; } = null!;

        public bool IsCorrect { get; set; }

        public int OrderIndex { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public AttemptQuestion AttemptQuestion { get; set; } = null!;

        public Option Option { get; set; } = null!;

        public ICollection<AttemptAnswer> SelectedAnswers { get; set; }
            = new List<AttemptAnswer>();
    }
}
