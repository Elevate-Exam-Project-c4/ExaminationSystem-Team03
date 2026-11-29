using exam_system.Domain.Common;

namespace exam_system.Domain.Entities.Identity
{
    public class OtpCode : SoftDeletableEntity<int>
    {
        public string Email { get; set; } = null!;

        public string CodeHash { get; set; } = null!;

        public DateTime ExpiresAt { get; set; }

        public bool IsUsed { get; set; }

        public int AttemptCount { get; set; }

        public bool IsResend { get; set; }
    }
}
