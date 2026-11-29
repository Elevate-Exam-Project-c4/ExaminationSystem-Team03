using exam_system.Common.Enums;
using exam_system.Domain.Entities.Quizzes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations.QuizConfiguration
{
    public class QuizConfiguration : IEntityTypeConfiguration<Quiz>
    {
        public void Configure(EntityTypeBuilder<Quiz> builder)
        {
            builder.ToTable("Quizzes", table =>
            {
                table.HasCheckConstraint(
                    "CK_Quizzes_EndDate",
                    "[EndDate] > [StartDate]");

                table.HasCheckConstraint(
                    "CK_Quizzes_DurationMinutes",
                    "[DurationMinutes] > 0");

                table.HasCheckConstraint(
                    "CK_Quizzes_PassScore",
                    "[PassScore] >= 0 AND [PassScore] <= 100");

                table.HasCheckConstraint(
                    "CK_Quizzes_MaxAttempts",
                    "[MaxAttempts] IS NULL OR [MaxAttempts] > 0");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Title)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(x => x.PassScore)
                .HasPrecision(5, 2)
                .HasDefaultValue(60.00m);

            builder.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasDefaultValue(QuizStatus.Draft);

            builder.HasIndex(x => new
            {
                x.DiplomaId,
                x.Status,
                x.IsDeleted
            });

            builder.HasOne(x => x.Diploma)
                .WithMany(x => x.Quizzes)
                .HasForeignKey(x => x.DiplomaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
