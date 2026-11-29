using Ecommerce.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Command.Google
{
    public sealed record LoginWithGoogleCommand(ExternalUserInfo UserInfo) : IRequest<Result<TokenResponse>>;
    

    public sealed record ExternalUserInfo(string Provider,
    string ProviderKey,
    string? Email,
    bool EmailVerified,
    string? FirstName,
    string? LastName);
    
    
}
