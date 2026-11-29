using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Command.Register
{
    public class RegisterCommandHandler(IIdentityService identityService) : IRequestHandler<RegisterCommand, Result<string>>
    {
        private readonly IIdentityService _identityService = identityService;

        public async  Task<Result<string>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {

            var result = await _identityService.Register(request.Email, request.Password, request.FirstName, request.LastName);

            if (result.IsError)
            {
                return result.Errors;
            }
            else
            {
                return "Register Go Successfully , Please Check Your Email To confirm Your Email ";
            }


        }
    }
}
