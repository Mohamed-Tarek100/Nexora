using Ecommerce.Application.Common.Interfaces;
using System.Security.Claims;

namespace Ecommerce.Api.Helper
{
    public class CurrenUser(IHttpContextAccessor accessor):IUser
    {
       
        public string? Id => accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
    }
}
