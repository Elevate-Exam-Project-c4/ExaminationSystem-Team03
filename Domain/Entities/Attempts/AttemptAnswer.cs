using exam_system.Domain.Common;

namespace exam_system.Domain.Entities.Attempts
{
    public class AttemptAnswer : SoftDeletableEntity<int>
    {
        public Guid AttemptId { get; set; }

        public Guid QuestionId { get; set; }

        public Guid? SelectedOptionId { get; set; }

        public bool? IsCorrect { get; set; }

        public DateTime AnsweredAt { get; set; }

        public QuizAttempt Attempt { get; set; } = null!;

        public AttemptQuestion AttemptQuestion { get; set; } = null!;

        public AttemptQuestionOption? SelectedOption { get; set; }
    }
}
