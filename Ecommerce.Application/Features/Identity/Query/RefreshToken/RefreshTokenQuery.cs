using Ecommerce.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Query.RefreshToken
{
    public sealed record RefreshTokenQuery(string ExpiredAccessToken, string refreshtoken):IRequest<Result<TokenResponse>>;
   
}
