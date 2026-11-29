using Ecommerce.Application.Features.Identity;
using Ecommerce.Application.Features.Identity.Command.Google;
using Ecommerce.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Common.Interfaces
{
    public interface IExternalAuthService
    {
        public  Task<Result<TokenResponse>> LoginAsync(ExternalUserInfo info, CancellationToken ct);
    }
}
