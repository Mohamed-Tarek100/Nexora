using Ecommerce.Application.Common.Errors;
using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Query.RefreshToken
{
    public class RefreshTokenQueryHandler(
        IAppDbContext context,
        ITokenProvider tokenProvider,
        ILogger<RefreshTokenQueryHandler> logger,
        IIdentityService identityService) : IRequestHandler<RefreshTokenQuery, Result<TokenResponse>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ITokenProvider _tokenProvider = tokenProvider;
        private readonly ILogger<RefreshTokenQueryHandler> _logger = logger;
        private readonly IIdentityService _identityService = identityService;

        public async Task<Result<TokenResponse>> Handle(RefreshTokenQuery request, CancellationToken cancellationToken)
        {
            var claims =  _tokenProvider.GetPrincipalFromExpiredToken(request.ExpiredAccessToken);

            if(claims is null)
            {
                _logger.LogError("Invalid Expires Access Token");
                return ApplicationErrors.InvalidCreadintials ;
            }

            var userId = claims.FindFirst(ClaimTypes.NameIdentifier)!.Value;

            if(userId is null)
            {
                _logger.LogError("User Id is Invalid ");
                return ApplicationErrors.UserNotFound;                
            }

            var user = await _identityService.GetUserByIdAsync(userId, cancellationToken);

            if (user is null)
            {
                _logger.LogError("Get user by id error occurred: {ErrorDescription}", user!.TopError.Description);
                return user!.Errors;
            }


            var resfreshToken = await _context.RefreshTokens
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Token == request.refreshtoken && x.UserId == userId, cancellationToken);
            if (resfreshToken is null || resfreshToken.ExpiresOnUtc <= DateTime.UtcNow||resfreshToken.IsRevoked)
            {
                _logger.LogError("Refresh token has expired");

                return ApplicationErrors.RefreshTokenExpired;
            }

            var generateTokenResult = await _tokenProvider.GenerateJwtTokenAsync(user.Value, cancellationToken);
            if (generateTokenResult.IsError)
            {
                _logger.LogError("Generate token error occurred: {ErrorDescription}", generateTokenResult.TopError.Description);

                return generateTokenResult.Errors;
            }

            return generateTokenResult.Value;

        }
    }
}
