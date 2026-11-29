using Ecommerce.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Command.ConfirmEmail
{
    public sealed record ConfimEmailCommand(string UserId, string Code) : IRequest<Result<string>>;
    
}
