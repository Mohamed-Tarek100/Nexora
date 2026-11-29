using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Command.Google
{
    public class LoginWihtGoogleCommandHandler(IExternalAuthService externalAuthService) : IRequestHandler<LoginWithGoogleCommand, Result<TokenResponse>>
    {
        private readonly IExternalAuthService _externalAuthService = externalAuthService;

        public async Task<Result<TokenResponse>> Handle(LoginWithGoogleCommand request, CancellationToken cancellationToken)
        {
            var result = await _externalAuthService.LoginAsync(request.UserInfo, cancellationToken);
            if(result.IsError)
            {
                return result.Errors;
            }

            return result.Value;
        }
    }
}
