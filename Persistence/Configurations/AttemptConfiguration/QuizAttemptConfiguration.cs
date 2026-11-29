using exam_system.Common.Enums;
using exam_system.Domain.Entities.Attempts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations.AttemptConfiguration
{
    public class QuizAttemptConfiguration : IEntityTypeConfiguration<QuizAttempt>
    {
        public void Configure(EntityTypeBuilder<QuizAttempt> builder)
        {
            builder.ToTable("QuizAttempts", table =>
            {
                table.HasCheckConstraint(
                    "CK_QuizAttempts_PassScoreSnapshot",
                    "[PassScoreSnapshot] >= 0 AND [PassScoreSnapshot] <= 100");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasDefaultValue(AttemptStatus.InProgress);

            builder.Property(x => x.Score)
                .HasPrecision(5, 2);

            builder.Property(x => x.PassScoreSnapshot)
                .HasPrecision(5, 2);

            builder.Property(x => x.QuizTitleSnapshot)
                .HasMaxLength(200)
                .IsRequired();

            builder.HasIndex(x => x.StudentId)
                .IsUnique()
                .HasFilter("[Status] = 'InProgress' AND [IsDeleted] = 0");

            builder.HasIndex(x => new
            {
                x.StudentId,
                x.QuizId
            });

            builder.HasIndex(x => new
            {
                x.QuizId,
                x.Status,
                x.Deadline
            });

            builder.HasIndex(x => new
            {
                x.StudentId,
                x.SubmittedAt
            });

            builder.HasIndex(x => new
            {
                x.Status,
                x.Deadline
            });

            builder.HasOne(x => x.Student)
                .WithMany(x => x.QuizAttempts)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Quiz)
                .WithMany(x => x.QuizAttempts)
                .HasForeignKey(x => x.QuizId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
