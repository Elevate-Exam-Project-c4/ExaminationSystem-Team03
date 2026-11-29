using exam_system.Domain.Entities.Questions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations.QuestionsConfiguration
{
    public class QuestionOptionConfiguration : IEntityTypeConfiguration<QuestionOption>
    {
        public void Configure(EntityTypeBuilder<QuestionOption> builder)
        {
            builder.ToTable("QuestionOptions");

            builder.HasKey(x => new
            {
                x.QuestionId,
                x.OptionId
            });

            builder.HasIndex(x => new
            {
                x.OptionId,
                x.IsDeleted
            });
            builder.HasIndex(x => new
            {
                x.QuestionId,
                x.OrderIndex
            })
             .IsUnique()
             .HasFilter("[IsDeleted] = 0");
            builder.HasIndex(x => x.QuestionId)
                .IsUnique()
                .HasFilter("[IsCorrect] = 1 AND [IsDeleted] = 0");
            builder.HasQueryFilter(x => !x.IsDeleted);
            builder.HasOne(x => x.Question)
                .WithMany(x => x.QuestionOptions)
                .HasForeignKey(x => x.QuestionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Option)
                .WithMany(x => x.QuestionOptions)
                .HasForeignKey(x => x.OptionId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
