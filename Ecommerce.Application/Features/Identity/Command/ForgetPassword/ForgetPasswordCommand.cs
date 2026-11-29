using Ecommerce.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Command.ForgetPassword
{
    public sealed record ForgetPasswordCommand(string Email) : IRequest<Result>;
    
}
