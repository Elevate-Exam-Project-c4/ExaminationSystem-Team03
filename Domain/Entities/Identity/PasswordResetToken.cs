using exam_system.Domain.Common;

namespace exam_system.Domain.Entities.Identity
{
    public class PasswordResetToken : SoftDeletableEntity<int>
    {
        public Guid UserId { get; set; }

        public string TokenHash { get; set; } = null!;

        public DateTime ExpiresAt { get; set; }

        public bool IsUsed { get; set; }

        public ApplicationUser User { get; set; } = null!;
    }
}
