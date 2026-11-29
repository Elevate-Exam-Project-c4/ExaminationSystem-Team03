using exam_system.Domain.Entities.Attempts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations.AttemptConfiguration
{
    public class AttemptAnswerConfiguration : IEntityTypeConfiguration<AttemptAnswer>
    {
        public void Configure(EntityTypeBuilder<AttemptAnswer> builder)
        {
            builder.ToTable("AttemptAnswers");

            builder.HasKey(x => x.Id);

            builder.HasIndex(x => new
            {
                x.AttemptId,
                x.QuestionId
            }).IsUnique();

            builder.HasOne(x => x.Attempt)
                .WithMany(x => x.AttemptAnswers)
                .HasForeignKey(x => x.AttemptId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.AttemptQuestion)
                .WithOne(x => x.AttemptAnswer)
                .HasForeignKey<AttemptAnswer>(x => new
                {
                    x.AttemptId,
                    x.QuestionId
                })
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.SelectedOption)
                .WithMany(x => x.SelectedAnswers)
                .HasForeignKey(x => new
                {
                    x.AttemptId,
                    x.QuestionId,
                    x.SelectedOptionId
                })
                .HasPrincipalKey(x => new
                {
                    x.AttemptId,
                    x.QuestionId,
                    x.OptionId
                })
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
