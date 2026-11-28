using exam_system.Domain.Common;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Domain.Entities.Identity;

namespace exam_system.Domain.Entities.Enrollments
{
    public class Enrollment : SoftDeletableEntity<int>
    {
        public Guid StudentId { get; set; }

        public Guid DiplomaId { get; set; }

        public DateTime EnrolledAt { get; set; }

        public ApplicationUser Student { get; set; } = null!;

        public Diploma Diploma { get; set; } = null!;
    }
}
