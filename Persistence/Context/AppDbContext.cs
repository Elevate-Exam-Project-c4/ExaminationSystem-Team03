using exam_system.Domain.Entities.Attempts;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Domain.Entities.Enrollments;
using exam_system.Domain.Entities.Identity;
using exam_system.Domain.Entities.Questions;
using exam_system.Domain.Entities.Quizzes;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Persistence.Context;

public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    // Identity
    public DbSet<OtpCode> OtpCodes => Set<OtpCode>();

    public DbSet<PasswordResetOtp> PasswordResetOtps
        => Set<PasswordResetOtp>();

    public DbSet<PasswordResetToken> PasswordResetTokens
        => Set<PasswordResetToken>();

    public DbSet<RefreshToken> RefreshTokens
        => Set<RefreshToken>();

    // Catalog
    public DbSet<Diploma> Diplomas => Set<Diploma>();

    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    public DbSet<Quiz> Quizzes => Set<Quiz>();

    // Questions
    public DbSet<Question> Questions => Set<Question>();

    public DbSet<Option> Options => Set<Option>();

    public DbSet<QuestionOption> QuestionOptions
        => Set<QuestionOption>();

    public DbSet<QuizQuestion> QuizQuestions
        => Set<QuizQuestion>();

    // Attempts
    public DbSet<QuizAttempt> QuizAttempts
        => Set<QuizAttempt>();

    public DbSet<AttemptQuestion> AttemptQuestions
        => Set<AttemptQuestion>();

    public DbSet<AttemptQuestionOption> AttemptQuestionOptions
        => Set<AttemptQuestionOption>();

    public DbSet<AttemptAnswer> AttemptAnswers
        => Set<AttemptAnswer>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

}
