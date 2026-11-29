using Ecommerce.Application.Features.Identity.Dtos;
using Ecommerce.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Common.Interfaces
{
    public interface IIdentityService
    {

        public  Task<Result> Register(string email, string Password, string FirstName, string LastName);

        public Task<Result> ConfirmEmail(string UserId, string Code);

        public Task<Result<AppUserDto>> AuthenticateAsync(string email, string Password);

        public  Task<Result<AppUserDto>> GetUserByIdAsync(string UserId, CancellationToken cancellationToken);

        public Task<Result> SendResetPasswordCodeAsync(string Email);

        public Task<Result> ResetPasswordAsync(string Email, string code, string newPassword);

    }
}
