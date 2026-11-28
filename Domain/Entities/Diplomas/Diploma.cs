using exam_system.Domain.Common;
using exam_system.Domain.Entities.Enrollments;
using exam_system.Domain.Entities.Quizzes;

namespace exam_system.Domain.Entities.Diplomas
{
    public class Diploma : SoftDeletableEntity<Guid>
    {
        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; }
            = new List<Enrollment>();

        public ICollection<Quiz> Quizzes { get; set; }
            = new List<Quiz>();
    }
}
