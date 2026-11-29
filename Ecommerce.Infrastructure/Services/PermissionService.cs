using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Infrastructure.Services
{
    public class PermissionService(AppDbContext context) : IPermissionService
    {
        private readonly AppDbContext _context = context;

        public async  Task<IList<string>> GetPermissionsAsync(IEnumerable<string> roles, CancellationToken ct = default)
        {
            var userPermissions = await(from r in _context.Roles
                                        join p in _context.RoleClaims
                                        on r.Id equals p.RoleId
                                        where roles.Contains(r.Name)
                                        select p.ClaimValue)
                                        .Distinct()
                                        .ToListAsync(ct);


            return userPermissions;
        }
    }
}
