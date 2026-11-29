using Ecommerce.Domain.Features.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Infrastructure.Data.Configurations
{
    public class RefreshTokenConfigurations : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {

            builder.ToTable("RefreshTokens");

            builder.HasKey(x => x.Id).IsClustered(false);

            builder.HasIndex(x => x.Token).IsUnique();

            builder.Property(rt => rt.UserId).IsRequired();

            builder.Property(rt => rt.ExpiresOnUtc).IsRequired();


        }
    }
}
