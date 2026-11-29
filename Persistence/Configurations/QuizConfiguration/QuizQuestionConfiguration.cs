using exam_system.Domain.Entities.Quizzes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations.QuizConfiguration
{
    public class QuizQuestionConfiguration : IEntityTypeConfiguration<QuizQuestion>
    {
        public void Configure(EntityTypeBuilder<QuizQuestion> builder)
        {
            builder.ToTable("QuizQuestions");

            builder.HasKey(x => new
            {
                x.QuizId,
                x.QuestionId
            });

            builder.HasIndex(x => new
            {
                x.QuestionId,
                x.IsDeleted
            });

            builder.HasIndex(x => new
            {
                x.QuizId,
                x.OrderIndex
            })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
            builder.HasQueryFilter(x => !x.IsDeleted);
            builder.HasOne(x => x.Quiz)
                .WithMany(x => x.QuizQuestions)
                .HasForeignKey(x => x.QuizId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Question)
                .WithMany(x => x.QuizQuestions)
                .HasForeignKey(x => x.QuestionId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
