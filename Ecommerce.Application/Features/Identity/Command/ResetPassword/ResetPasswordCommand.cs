using Ecommerce.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Command.ResetPassword
{
    public sealed record ResetPasswordCommand(string Email, string Code, string NewPassword):IRequest<Result>;
    
}
