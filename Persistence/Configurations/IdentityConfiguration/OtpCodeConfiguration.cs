using exam_system.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations.IdentityConfiguration
{
    public class OtpCodeConfiguration : IEntityTypeConfiguration<OtpCode>
    {
        public void Configure(EntityTypeBuilder<OtpCode> builder)
        {
            builder.ToTable("OtpCodes");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Email)
                .HasMaxLength(320)
                .IsRequired();

            builder.Property(x => x.CodeHash)
                .IsRequired();

            builder.HasIndex(x => x.Email)
                .IsUnique()
                .HasFilter("[IsUsed] = 0 AND [IsDeleted] = 0");

            builder.HasIndex(x => new
            {
                x.Email,
                x.CreatedAt,
                x.IsResend
            });

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
