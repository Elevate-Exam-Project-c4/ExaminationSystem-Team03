using exam_system.Common.Enums;
using exam_system.Domain.Common;
using exam_system.Domain.Entities.Attempts;
using exam_system.Domain.Entities.Diplomas;

namespace exam_system.Domain.Entities.Quizzes
{
    public class Quiz : SoftDeletableEntity<Guid>
    {
        public Guid DiplomaId { get; set; }

        public string Title { get; set; } = null!;

        public string? Instructions { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int DurationMinutes { get; set; }

        public decimal PassScore { get; set; } = 60.00m;

        public int? MaxAttempts { get; set; }

        public QuizStatus Status { get; set; } = QuizStatus.Draft;

        public DateTime? PublishedAt { get; set; }

        public Diploma Diploma { get; set; } = null!;

        public ICollection<QuizQuestion> QuizQuestions { get; set; }
            = new List<QuizQuestion>();

        public ICollection<QuizAttempt> QuizAttempts { get; set; }
            = new List<QuizAttempt>();
    }
}
