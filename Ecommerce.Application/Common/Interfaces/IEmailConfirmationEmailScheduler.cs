using Ecommerce.Application.Features.Identity.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Common.Interfaces
{
    public interface IEmailConfirmationEmailScheduler
    {
         void Enqueue(AppUserConfirmationEmailDto user, string code,string origin);
    }
}
