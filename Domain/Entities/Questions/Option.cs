using exam_system.Domain.Common;

namespace exam_system.Domain.Entities.Questions
{
    public class Option : SoftDeletableEntity<Guid>
    {
        public string Text { get; set; } = null!;

        public ICollection<QuestionOption> QuestionOptions { get; set; }
            = new List<QuestionOption>();
    }
}
