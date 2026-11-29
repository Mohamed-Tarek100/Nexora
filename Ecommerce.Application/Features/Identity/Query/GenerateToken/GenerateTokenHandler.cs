using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Domain.Features.Result;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Query.GenerateToken
{
    public class GenerateTokenHandler(
        IIdentityService identityService,
        ITokenProvider tokenProvider,
        ILogger<GenerateTokenHandler> logger) : IRequestHandler<GenerateTokenQuery, Result<TokenResponse>>
    {
        private readonly IIdentityService _identityService = identityService;
        private readonly ITokenProvider _tokenProvider = tokenProvider;
        private readonly ILogger<GenerateTokenHandler> _logger = logger;

        public async Task<Result<TokenResponse>> Handle(GenerateTokenQuery request, CancellationToken cancellationToken)
        {
            var userResponse = await _identityService.AuthenticateAsync(request.Email, request.Password);

            if (userResponse.IsError)
            {
                return userResponse!.Errors;
            }

            var generateTokenResult = await _tokenProvider.GenerateJwtTokenAsync(userResponse.Value, cancellationToken);
            if (generateTokenResult.IsError)
            {
                _logger.LogError("Generate token error occurred: {ErrorDescription}", generateTokenResult.TopError.Description);
                return generateTokenResult.Errors;
            }
            return generateTokenResult.Value;
        }
    }
}
