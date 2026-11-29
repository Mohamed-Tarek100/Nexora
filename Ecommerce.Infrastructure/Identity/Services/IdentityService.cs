using Ecommerce.Application.Common.Errors;
using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Application.Features.Identity.Dtos;
using Ecommerce.Domain.Features.Result;
using Ecommerce.Infrastructure.BackgroundJobs;
using Ecommerce.Infrastructure.Errors;
using Ecommerce.Infrastructure.Identity.Models;
using Hangfire.Common;
using Hangfire.States;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Infrastructure.Identity.Services
{
    public class IdentityService(
        UserManager<AppUser> userManager,
        IEmailConfirmationEmailScheduler confirmationEmailScheduler,
        ISendResetPasswordCodeScheduler sendResetPasswordCodeScheduler,
        ILogger<IdentityService> logger,
        IHttpContextAccessor httpContextAccessor,
        SignInManager<AppUser> signInManager):IIdentityService
    {
        private readonly UserManager<AppUser> _userManager = userManager;
        private readonly IEmailConfirmationEmailScheduler _confirmationEmailScheduler = confirmationEmailScheduler;
        private readonly ISendResetPasswordCodeScheduler _sendResetPasswordCodeScheduler = sendResetPasswordCodeScheduler;
        private readonly ILogger<IdentityService> _logger = logger;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly SignInManager<AppUser> _signInManager = signInManager;

        public async Task<Result> Register(string email, string Password, string FirstName, string LastName)
        {
            var isEmailExist = await _userManager.Users.AnyAsync(x => x.Email == email);
            if (isEmailExist)
            {
                return Error.Conflict("Register Conflict", "Regsiter Conflicted Because Duplicated Email");
            }

            var user = new AppUser
            {
                Email = email,
                FirstName = FirstName,
                LastName = LastName
               ,
                UserName = email
            };

            var userConfirmation = new AppUserConfirmationEmailDto
            {
                FirstName = user.FirstName,
                LastName= user.LastName,
                Userid=user.Id,
                Email=user.Email,
                
            };

            var result = await _userManager.CreateAsync(user, Password);

            if (!result.Succeeded)
            {
                var error = result.Errors.First();

                return Error.Failure(error.Code, error.Description);

            }
            // generate verfication code to confirm email 
            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

            //var job = Job.FromExpression<IdentityService>(x => x.EmailConfirmation(user, code));

            //_jobClient.Create(
            //    job,
            //    new EnqueuedState(HangfireQueues.Emails));
            //await EmailConfirmation(user, code);


      
            var origin = _httpContextAccessor.HttpContext?.Request.Headers.Origin.ToString();


            try
            {
               _confirmationEmailScheduler.Enqueue(userConfirmation, code , origin!);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to enqueue register email job for user_{Id}",user.Id);
            }

            

            return Result.Success;

        }

        public async Task<Result> ConfirmEmail(string UserId, string Code)
        {
            var user = await _userManager.FindByIdAsync(UserId);
            if (user is null)
            {
                return ApplicationErrors.UserNotFound;
            }
            string? decodedCode;
            try
            {
                decodedCode = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(Code));

            }
            catch (FormatException)
            {
                return InfrastructureErrors.InvalidCode;
            }

            var result = await _userManager.ConfirmEmailAsync(user, decodedCode);
            //if (result.Succeeded)
            //{
            //    await _userManager.AddToRoleAsync(user, DefaultRole.Member);
            //    return true;
            //}

            if (result.Succeeded)
            {

                return Result.Success;
            }
            else
            {


                var error = result.Errors.First();

                return Error.Failure(error.Code, error.Description);
            }

        }


        public async Task<Result<AppUserDto>> AuthenticateAsync(string email, string Password)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user is null)
            {
                return Error.NotFound("User_Not_Found", $"User with email {UtilityService.MaskEmail(email)} not found");
            }

            if (!user.EmailConfirmed)
            {
                return Error.Conflict("Email_Not_Confirmed", $"email '{UtilityService.MaskEmail(email)}' not confirmed");
            }

            //var checkpassword = await _userManager.CheckPasswordAsync(user, Password);
            //if (!checkpassword)
            //{
            //    return Error.Conflict("Invalid_Login_Attempt", "Email / Password are incorrect");
            //}

            // sign in manger for lock out user 
            var checkPassword = await _signInManager.PasswordSignInAsync(email, Password, false, true);
            if (checkPassword.IsLockedOut)
            {
                return InfrastructureErrors.LockOut;
            }
            if (!checkPassword.Succeeded)
            {
                return Error.Conflict("Invalid_Login_Attempt", "Email / Password are incorrect");
            }

            return new AppUserDto(user.Id, user.Email!, user.FirstName, user.LastName, await _userManager.GetRolesAsync(user), await _userManager.GetClaimsAsync(user));
        }

        public async Task<Result<AppUserDto>> GetUserByIdAsync(string UserId, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(UserId) ?? throw new InvalidOperationException(nameof(UserId)); ;


            var roles = await _userManager.GetRolesAsync(user);

            var calims = await _userManager.GetClaimsAsync(user);


            return new AppUserDto(user.Id, user.Email!, user.FirstName, user.LastName, roles, calims);

        }


        public async Task<Result> SendResetPasswordCodeAsync(string Email)
        {
            var user = await _userManager.FindByEmailAsync(Email);
            if (user is null)
            {
                // misleading 
                return Result.Success;
            }
            if (!user.EmailConfirmed)
            {
                return InfrastructureErrors.EmailNotConfirmed;
            }

            var userConfirmation = new AppUserConfirmationEmailDto
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Userid = user.Id,
                Email = user.Email!,

            };
            var code = await _userManager.GeneratePasswordResetTokenAsync(user);

            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

            var origin = _httpContextAccessor.HttpContext?.Request.Headers.Origin.ToString();


            try
            {
                _sendResetPasswordCodeScheduler.Enqueue(userConfirmation, code, origin!);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to enqueue Forget Password Email job for user_{Id}", user.Id);
            }

            // await SendResetEmailAsync(user, code)   ;

            return Result.Success;

        }


        public async Task<Result> ResetPasswordAsync(string Email, string code, string newPassword)
        {
            var user = await _userManager.FindByEmailAsync(Email);

            if (user is null)
            {
                // misleading
                return InfrastructureErrors.InvalidCode;
            }

            IdentityResult result;

            try
            {
                var decodedcode = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
                result = await _userManager.ResetPasswordAsync(user, decodedcode, newPassword);

                if(!result.Succeeded)
                {
                    return InfrastructureErrors.InvalidCodeForResetPassword;
                }

            }
            catch (FormatException)
            {
                result = IdentityResult.Failed(_userManager.ErrorDescriber.InvalidToken());
            }

            if (result.Succeeded)
            {
                return Result.Success;
            }

            var error = result.Errors.First();

            return Error.Failure(error.Code, error.Description);


        }


    }
}
