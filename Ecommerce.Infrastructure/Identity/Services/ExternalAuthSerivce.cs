using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Application.Features.Identity;
using Ecommerce.Application.Features.Identity.Command.Google;
using Ecommerce.Application.Features.Identity.Dtos;
using Ecommerce.Domain.Features.Result;
using Ecommerce.Infrastructure.Errors;
using Ecommerce.Infrastructure.Identity.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace Ecommerce.Infrastructure.Identity.Services
{
    public class ExternalAuthSerivce(UserManager<AppUser> userManager, ITokenProvider tokenProvider, ILogger<ExternalAuthSerivce> logger) : IExternalAuthService
    {
        private readonly UserManager<AppUser> _userManager = userManager;
        private readonly ITokenProvider _tokenProvider = tokenProvider;
        private readonly ILogger<ExternalAuthSerivce> _logger = logger;

        public async Task<Result<TokenResponse>> LoginAsync(ExternalUserInfo info, CancellationToken ct)
        {
            var user = await _userManager.FindByLoginAsync(info.Provider, info.ProviderKey);// we seaech for user in asp.login table

            if (user is null)
            {
                user = await _userManager.FindByEmailAsync(info.Email!);

                if (user is null)
                {
                    user = new AppUser
                    {
                        UserName = info.Email,
                        Email = info.Email,
                        EmailConfirmed = true,
                        FirstName = info.FirstName!,
                        LastName = info.LastName!


                    };

                    var created = await userManager.CreateAsync(user);
                    if (!created.Succeeded)
                    {
                        _logger.LogError("Create User{id} Failed after Authenticated By Google Failed", user.Id);
                        return InfrastructureErrors.CreatedUserFailed;
                    }

                }
                else if (!user.EmailConfirmed)
                {
                    return InfrastructureErrors.EmailNotConfirmed;
                }

                var linked = await userManager.AddLoginAsync(user, new UserLoginInfo(info.Provider, info.ProviderKey, info.Provider));

                if(!linked.Succeeded)
                {
                    return InfrastructureErrors.LinkedFailed;
                }

            }

            if (await _userManager.IsLockedOutAsync(user))
            {
                return InfrastructureErrors.AccountLockedout;
            }

            var appUserDto = new AppUserDto(
     UserId: user.Id,
     Email: user.Email!,
     FirstName: user.FirstName,
     LasyName: user.LastName,
     Roles: new List<string>(),
     Claims: new List<Claim>()
 );

            var Jwt =await  _tokenProvider.GenerateJwtTokenAsync(appUserDto, ct);

            if(Jwt.IsError)
            {
                _logger.LogError("Create Jwt Go Wrong");
                return Jwt.Errors;
            }

            return Jwt.Value; 


        }
    }
}