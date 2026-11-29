using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Command.ResetPassword
{
    public class ResetPasswordCommandHandler(IIdentityService identityService) : IRequestHandler<ResetPasswordCommand, Result>
    {
        private readonly IIdentityService _identityService = identityService;

        public async Task<Result> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            var result = await _identityService.ResetPasswordAsync(request.Email, request.Code, request.NewPassword);

            if(result.IsError)
            {
                return result.Errors;
            }

            return Result.Success;
        }
    }
}
