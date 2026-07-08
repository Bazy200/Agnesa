using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ASPKnjizara.DataAccess.Configurations
{
    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.Property(x => x.UserEmail).HasMaxLength(100).IsRequired();
            builder.Property(x => x.UseCaseId).HasMaxLength(100).IsRequired();
            builder.Property(x => x.UseCaseName).HasMaxLength(200).IsRequired();
            builder.Property(x => x.ExceptionType).HasMaxLength(200);
            builder.Property(x => x.ExceptionMessage).HasMaxLength(2000);
        }
    }
}
