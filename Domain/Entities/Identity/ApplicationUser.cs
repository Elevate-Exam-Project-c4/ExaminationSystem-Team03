using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using exam_system.Domain.Entities.Enrollments;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Domain.Entities.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string FullName { get; set; } = null!;

        public UserRole Role { get; set; } = UserRole.Student;

        public AccountStatus AccountStatus { get; set; }
            = AccountStatus.Pending;

        public int FailedLoginAttempts { get; set; }

        public DateTime? LastActivityAt { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public DateTime? DeletedAt { get; set; }

        public bool IsDeleted { get; set; }

        public ICollection<PasswordResetOtp> PasswordResetOtps { get; set; }
            = new List<PasswordResetOtp>();

        public ICollection<PasswordResetToken> PasswordResetTokens { get; set; }
            = new List<PasswordResetToken>();

        public ICollection<RefreshToken> RefreshTokens { get; set; }
            = new List<RefreshToken>();

        public ICollection<Enrollment> Enrollments { get; set; }
            = new List<Enrollment>();

        public ICollection<QuizAttempt> QuizAttempts { get; set; }
            = new List<QuizAttempt>();
    }
}
