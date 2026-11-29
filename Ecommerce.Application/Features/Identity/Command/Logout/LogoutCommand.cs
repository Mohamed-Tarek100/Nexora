using Ecommerce.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Command.Logout
{
    public sealed record LogoutCommand(string RefreshToken) : IRequest<Result<string>>;
    
}
