namespace exam_system.Domain.Entities.Questions
{
    public class QuestionOption
    {
        public Guid QuestionId { get; set; }

        public Guid OptionId { get; set; }

        public bool IsCorrect { get; set; }

        public int OrderIndex { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public DateTime? DeletedAt { get; set; }

        public bool IsDeleted { get; set; }

        public Question Question { get; set; } = null!;

        public Option Option { get; set; } = null!;
    }
}
