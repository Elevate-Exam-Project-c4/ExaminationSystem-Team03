using exam_system.Common.Enums;
using exam_system.Domain.Common;
using exam_system.Domain.Entities.Identity;
using exam_system.Domain.Entities.Quizzes;

namespace exam_system.Domain.Entities.Attempts
{
    public class QuizAttempt : SoftDeletableEntity<Guid>
    {
        public Guid StudentId { get; set; }

        public Guid QuizId { get; set; }

        public AttemptStatus Status { get; set; }
            = AttemptStatus.InProgress;

        public DateTime StartTime { get; set; }

        public DateTime Deadline { get; set; }

        public int NavigationVersion { get; set; }

        public int CurrentQuestionIndex { get; set; }

        public DateTime? SubmittedAt { get; set; }

        public decimal? Score { get; set; }

        public bool? Passed { get; set; }

        public string QuizTitleSnapshot { get; set; } = null!;

        public decimal PassScoreSnapshot { get; set; }

        public ApplicationUser Student { get; set; } = null!;

        public Quiz Quiz { get; set; } = null!;

        public ICollection<AttemptQuestion> AttemptQuestions { get; set; }
            = new List<AttemptQuestion>();

        public ICollection<AttemptAnswer> AttemptAnswers { get; set; }
            = new List<AttemptAnswer>();
    }
}
