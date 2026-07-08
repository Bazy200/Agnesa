using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ASPKnjizara.DataAccess.Configurations
{
    public class RoleUseCaseConfiguration : IEntityTypeConfiguration<RoleUseCase>
    {
        public void Configure(EntityTypeBuilder<RoleUseCase> builder)
        {
            builder.HasKey(x => new { x.RoleId, x.UseCaseId });

            builder.HasOne(x => x.Role)
                .WithMany(r => r.RoleUseCases)
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.UseCase)
                .WithMany(u => u.RoleUseCases)
                .HasForeignKey(x => x.UseCaseId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
