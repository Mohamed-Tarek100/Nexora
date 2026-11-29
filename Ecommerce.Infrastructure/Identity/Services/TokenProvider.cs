using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Application.Features.Identity;
using Ecommerce.Application.Features.Identity.Dtos;
using Ecommerce.Domain.Features.Identity;
using Ecommerce.Domain.Features.Result;
using Ecommerce.Infrastructure.Identity.Models;
using Ecommerce.Infrastructure.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Ecommerce.Infrastructure.Identity.Services
{
    public class TokenProvider(
        UserManager<AppUser> userManager,
        IAppDbContext context,
        IPermissionService permissionService,
        IOptions<JwtOptions> options) : ITokenProvider
    {
        private readonly UserManager<AppUser> _userManager = userManager;
        private readonly IAppDbContext _context = context;
        private readonly IPermissionService _permissionService = permissionService;
        private readonly JwtOptions _options = options.Value;

        public async  Task<Result<TokenResponse>> GenerateJwtTokenAsync(AppUserDto user, CancellationToken ct = default)
        {
            var appUser = await _userManager.FindByIdAsync(user.UserId);

            var Roles = await _userManager.GetRolesAsync(appUser!);



            var tokenResult = await CreateAsync(user, Roles, await _permissionService.GetPermissionsAsync(Roles, ct), ct);
            if (tokenResult.IsError)
            {
                return tokenResult.Errors;
            }

            return tokenResult.Value;
        }

        private async Task<Result<TokenResponse>> CreateAsync(AppUserDto user, IEnumerable<string> roles, IEnumerable<string> Permissions, CancellationToken ct)
        {


            var issuer = _options.Issuer;
            var audience = _options.Audience;
            var key = _options.Secret;
            var expires = DateTime.UtcNow.AddMinutes(_options.TokenExpirationInMinutes);


            var claims = new List<Claim>
        {
            new (ClaimTypes.NameIdentifier, user.UserId!),
            new (ClaimTypes.Email, user.Email!),
            new (nameof(roles),JsonSerializer.Serialize(roles),JsonClaimValueTypes.JsonArray),
            new (nameof(Permissions),JsonSerializer.Serialize(Permissions),JsonClaimValueTypes.JsonArray)
        };



            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = expires,
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                    SecurityAlgorithms.HmacSha256Signature),
            };

            var tokenHandler = new JwtSecurityTokenHandler();

            var securityToken = tokenHandler.CreateToken(descriptor);

            var oldRefreshTokens = await _context.RefreshTokens
            .Where(x => x.UserId == user.UserId)
            .ExecuteDeleteAsync(ct);

            var refreshTokenResult = RefreshToken
            .Create(
                Guid.NewGuid(),
                GenerateRefreshToken(),
                user.UserId,
                DateTime.UtcNow.AddDays(7));

            var refreshToken = refreshTokenResult.Value;

            _context.RefreshTokens.Add(refreshToken);

            await _context.SaveChangesAsync(ct);

            return new TokenResponse
            {
                AccessToken = tokenHandler.WriteToken(securityToken),
                RefreshToken = refreshToken.Token,
                ExpiresOnUtc = expires
            };



        }


        public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Secret)),
                ValidateIssuer = true,
                ValidIssuer = _options.Issuer,
                ValidateAudience = true,
                ValidAudience = _options.Audience,
                ValidateLifetime = false,
                ClockSkew = TimeSpan.Zero
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

            if (securityToken is not JwtSecurityToken jwtSecurityToken ||
                !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new SecurityTokenException("Invalid token.");
            }

            return principal;
        }

        private static string GenerateRefreshToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        }

        public async Task RevokeRefreshTokenAsync(string RefreshToken, CancellationToken cancellationToken)
        {
            var refresh = await _context.RefreshTokens.FirstOrDefaultAsync(x => x.Token == RefreshToken, cancellationToken);

            if (refresh is null)
            {
                return ; 
            }

            refresh.RevokeRefreshToken();

            await _context.SaveChangesAsync(cancellationToken);





        }

        public async Task RevokeAllRefreshTokensAsync(string userId, CancellationToken cancellationToken)
        {
            await _context.RefreshTokens
                .Where(x => x.UserId == userId && x.RevokedAt==null).ExecuteUpdateAsync(s => s.SetProperty(x => x.RevokedAt, DateTime.UtcNow));


        }
    }
}
