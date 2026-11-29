using Ecommerce.Application.Common.Errors;
using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Domain.Features.Result;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Command.RevokeAllSessions
{
    internal class RevokeAllSessionsCommandHandler(ITokenProvider tokenProvider,IUser user,ILogger<RevokeAllSessionsCommandHandler>logger) : IRequestHandler<RevokeAllSessionsCommand, Result>
    {
        
        public async Task<Result> Handle(RevokeAllSessionsCommand request, CancellationToken cancellationToken)
        {

            if(string.IsNullOrWhiteSpace( user.Id))
            {
                logger.LogError("User_{id} not authenticated", user.Id);
                return ApplicationErrors.InvalidCreadintials;
            }
            await tokenProvider.RevokeAllRefreshTokensAsync(user.Id, cancellationToken);

            return Result.Success;
            
        }
    }
}
