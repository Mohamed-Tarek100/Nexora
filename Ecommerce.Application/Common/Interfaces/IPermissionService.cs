using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Common.Interfaces
{
    public interface IPermissionService
    {
        Task<IList<string>> GetPermissionsAsync(IEnumerable<string> roles, CancellationToken ct = default);
    }
}
