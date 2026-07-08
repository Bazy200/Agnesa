using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ASPKnjizara.DataAccess.Configurations
{
    public class AuthConfiguration : IEntityTypeConfiguration<AuthToken>
    {
        public void Configure(EntityTypeBuilder<AuthToken> builder)
        {
            builder.Property(x => x.TokenId).IsRequired().HasMaxLength(128);
            builder.HasIndex(x => x.TokenId).IsUnique()
                    .IncludeProperties(x => x.Invalidated_at);

            builder.HasOne(x => x.User)
                   .WithMany()
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.JwtToken)
                   .WithOne(x => x.RefreshToken)
                   .HasForeignKey<AuthToken>(x => x.BaseTokenId)
                   .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
