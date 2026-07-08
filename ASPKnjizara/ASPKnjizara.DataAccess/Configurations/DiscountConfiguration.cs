using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ASPKnjizara.DataAccess.Configurations
{
    public class DiscountConfiguration : IEntityTypeConfiguration<Discount>
    {
        public void Configure(EntityTypeBuilder<Discount> builder)
        {
            builder.Property(x => x.Percentage).IsRequired();
            builder.Property(x => x.DateFrom).IsRequired();
            builder.Property(x => x.DateTo).IsRequired();

            builder.HasOne(x => x.DiscountName)
                .WithMany(dn => dn.Discounts)
                .HasForeignKey(x => x.DiscountNameId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
