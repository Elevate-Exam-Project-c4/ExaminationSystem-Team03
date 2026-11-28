using exam_system.Domain.Entities.Attempts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations.AttemptConfiguration
{
    public class AttemptQuestionOptionConfiguration : IEntityTypeConfiguration<AttemptQuestionOption>
    {
        public void Configure(EntityTypeBuilder<AttemptQuestionOption> builder)
        {
            builder.ToTable("AttemptQuestionOptions");

            builder.HasKey(x => new
            {
                x.AttemptId,
                x.QuestionId,
                x.OptionId
            });

            builder.HasIndex(x => new
            {
                x.AttemptId,
                x.QuestionId,
                x.OrderIndex
            }).IsUnique();

            builder.HasOne(x => x.AttemptQuestion)
                .WithMany(x => x.AttemptQuestionOptions)
                .HasForeignKey(x => new
                {
                    x.AttemptId,
                    x.QuestionId
                })
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Option)
                .WithMany()
                .HasForeignKey(x => x.OptionId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
