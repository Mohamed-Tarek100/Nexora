using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Command.ForgetPassword
{
    public class ForgetPasswordCommandHandler(IIdentityService identityService) : IRequestHandler<ForgetPasswordCommand, Result>
    {
        private readonly IIdentityService _identityService = identityService;

        public async Task<Result> Handle(ForgetPasswordCommand request, CancellationToken cancellationToken)
        {
            var result=await _identityService.SendResetPasswordCodeAsync(request.Email);
            if(result.IsError)
            {
                return result.Errors;
            }

            return Result.Success;
        }
    }
}
