using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Command.ConfirmEmail
{
    public class ConfirmEmailCommandHandler(IIdentityService identityService) : IRequestHandler<ConfimEmailCommand, Result<string>>
    {
        private readonly IIdentityService _identityService = identityService;

        public async Task<Result<string>> Handle(ConfimEmailCommand request, CancellationToken cancellationToken)
        {
            var result = await _identityService.ConfirmEmail(request.UserId, request.Code);

            if(result.IsError)
            {
                return result.Errors;
            }

            return "Confim Email Go Successfully";

        }
    }
}
