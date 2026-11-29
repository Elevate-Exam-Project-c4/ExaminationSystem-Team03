using exam_system.Domain.Common;
using exam_system.Domain.Entities.Quizzes;

namespace exam_system.Domain.Entities.Questions
{
    public class Question : SoftDeletableEntity<Guid>
    {
        public string Text { get; set; } = null!;

        public string? Explanation { get; set; }

        public ICollection<QuestionOption> QuestionOptions { get; set; }
            = new List<QuestionOption>();

        public ICollection<QuizQuestion> QuizQuestions { get; set; }
            = new List<QuizQuestion>();
    }
}
