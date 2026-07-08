using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ASPKnjizara.DataAccess.Configurations
{
    public class DiscountNameConfiguration : IEntityTypeConfiguration<DiscountName>
    {
        public void Configure(EntityTypeBuilder<DiscountName> builder)
        {
            builder.Property(x => x.Name).HasMaxLength(100).IsRequired();

            builder.HasIndex(x => x.Name).IsUnique();
        }
    }
}
