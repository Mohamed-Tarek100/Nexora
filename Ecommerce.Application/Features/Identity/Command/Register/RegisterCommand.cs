using Ecommerce.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Command.Register
{
    public sealed record RegisterCommand(string FirstName, string LastName, string Email, string Password, string ConfirmPassword) 
        : IRequest<Result<string>>;
    
}
