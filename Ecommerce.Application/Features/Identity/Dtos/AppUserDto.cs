using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Dtos
{
    public sealed record AppUserDto(string UserId, string Email, string FirstName, string LasyName, IList<string> Roles, IList<Claim> Claims);
}
