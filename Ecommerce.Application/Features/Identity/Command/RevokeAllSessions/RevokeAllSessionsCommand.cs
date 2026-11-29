using Ecommerce.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Command.RevokeAllSessions
{
    public sealed record RevokeAllSessionsCommand : IRequest<Result>;
   
}
