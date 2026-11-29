using Ecommerce.Application.Features.Identity;
using Ecommerce.Application.Features.Identity.Dtos;
using Ecommerce.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace Ecommerce.Application.Common.Interfaces
{
    public interface ITokenProvider
    {
        Task<Result<TokenResponse>> GenerateJwtTokenAsync(AppUserDto user, CancellationToken ct = default);

        Task RevokeRefreshTokenAsync(string RefreshToken, CancellationToken cancellationToken);
        Task RevokeAllRefreshTokensAsync(string userId, CancellationToken cancellationToken);


        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
}
