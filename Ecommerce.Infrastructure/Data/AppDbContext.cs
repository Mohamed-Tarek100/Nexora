using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Domain.Features.Identity;
using Ecommerce.Infrastructure.Identity.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Infrastructure.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext>options) : IdentityDbContext<AppUser, IdentityRole, string>(options), IAppDbContext
    {
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>() ;

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
          
            return await base.SaveChangesAsync(cancellationToken);
        }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
