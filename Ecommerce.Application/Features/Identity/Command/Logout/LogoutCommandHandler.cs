using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Command.Logout
{
    public class LogoutCommandHandler(ITokenProvider tokenProvider) : IRequestHandler<LogoutCommand, Result<string>>
    {
        private readonly ITokenProvider _tokenProvider = tokenProvider;

        public async Task<Result<string>> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            if (!string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                await _tokenProvider.RevokeRefreshTokenAsync(request.RefreshToken, cancellationToken);
            }

            return "Loged Out Successfully";


        }
    }
}
