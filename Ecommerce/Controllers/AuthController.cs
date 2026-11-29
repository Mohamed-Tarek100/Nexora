using Ecommerce.Api.Helper;
using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Application.Features.Identity.Command.ConfirmEmail;
using Ecommerce.Application.Features.Identity.Command.ForgetPassword;
using Ecommerce.Application.Features.Identity.Command.Google;
using Ecommerce.Application.Features.Identity.Command.Logout;
using Ecommerce.Application.Features.Identity.Command.Register;
using Ecommerce.Application.Features.Identity.Command.ResetPassword;
using Ecommerce.Application.Features.Identity.Command.RevokeAllSessions;
using Ecommerce.Application.Features.Identity.Query.GenerateToken;
using Ecommerce.Application.Features.Identity.Query.RefreshToken;
using Google.Apis.Auth.AspNetCore3;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Ecommerce.Api.Controllers
{
    [Route("api/auth")]
    public class AuthController(ISender sender,IEmailNotification emailNotification,IConfiguration configuration):ApiController
    {

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] GenerateTokenQuery query, CancellationToken cancellationToken)
        {
            var result = await sender.Send(query, cancellationToken);

            if(result.IsError)
            {
                return Problem(result.Errors);
            }

            Response.SetAuthCookies(result.Value);

            return Success(result.Value,"Login Go Successfully");
            

        }




        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterCommand request,CancellationToken cancellationToken)
        {
            var command = new RegisterCommand(request.FirstName, request.LastName, request.Email, request.Password, request.ConfirmPassword);

            var result = await sender.Send(command, cancellationToken);

            return result.Match(x=>Success(result.Value,"Register Go Success ,please Check Your Email To Activate Your Account"), Problem);

        }

        [HttpPost("ConfirmEmail")]
        public async Task<IActionResult> ConfirmEmail([FromBody]ConfimEmailCommand request,CancellationToken cancellationToken)
        {
            var command = new ConfimEmailCommand(request.UserId, request.Code);

            var result = await sender.Send(command, cancellationToken);

            return result.Match(x=>Success("Confirm Email Go Successfully"), Problem);

        }


        [HttpPost("RefreshToken")]
        public async Task<IActionResult> RefreshToken([FromBody]RefreshTokenQuery request,CancellationToken cancellationToken)
        {
            var command = new RefreshTokenQuery(request.ExpiredAccessToken, request.refreshtoken);

            var result = await sender.Send(command, cancellationToken);

            if (result.IsError)
            {
                Response.ClearAuthCookies();
                return Problem(result.Errors);
            }

            Response.SetAuthCookies(result.Value);

            return Ok();

        }



        [HttpPost("logout")]
        public async Task<IActionResult> Logout(CancellationToken cancellationToken)
        {

            var refreshtoken = Request.Cookies[AuthCookiesHelper.RefreshTokenCookie];

            var result = await sender.Send(new LogoutCommand(refreshtoken!), cancellationToken);

            if (result.IsError)
            {
                return Problem(result.Errors);
            }

            Response.ClearAuthCookies();

            return Success("Loged out successfully");

        }

        [HttpPost("revoke-all-sessions")]
        [Authorize]
        public async Task<IActionResult> LogoutAll(CancellationToken ct)
        {
            var result = await sender.Send(new RevokeAllSessionsCommand(), ct);

            Response.ClearAuthCookies();

            return result.Match(() => NoContent(), Problem);
        }

        [HttpPost("test")]
        [Authorize]
        public async Task<IActionResult> test(CancellationToken ct)
        {
           return Ok("mm");
        }


        [HttpPost("ForgetPassword")]
        public async Task<IActionResult> ForgetPassword([FromBody] ForgetPasswordCommand command, CancellationToken cancellationToken)
        {

            var result = await sender.Send(command, cancellationToken);

            return result.Match(() => Ok(Success("Please Check Your Email")), Problem);
        }

        [HttpPost("reset-paasword")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand command, CancellationToken cancellationToken)
        {

            var result = await sender.Send(command, cancellationToken);

            return result.Match(() => Ok(Success("Password Changed Successfully")), Problem);
        }


        


        [HttpGet("login-with-google")]
        public IActionResult LoginWithGoogle()
        {
            var props = new AuthenticationProperties
            {
                RedirectUri = Url.Action(nameof(CallBack)) // when auhtenticated please google return user to this action !
            };

            return Challenge(props, GoogleOpenIdConnectDefaults.AuthenticationScheme);// Auth Google Schema
        }


        [HttpGet("callback")]
        public async Task<IActionResult>CallBack(CancellationToken ct)
        {
            var fornentUrl = configuration["Frontend:Url"];
            var auth = await HttpContext.AuthenticateAsync(IdentityConstants.ExternalScheme);// extraxt info from extrnal cookie 

            if(!auth.Succeeded||auth.Principal==null)
            {
                return Redirect($"{fornentUrl}/login?error=Google.Login.Failed");
            }

            var p = auth.Principal;

            var info = new ExternalUserInfo(
                  Provider: GoogleOpenIdConnectDefaults.AuthenticationScheme,
                  ProviderKey: p.FindFirstValue(ClaimTypes.NameIdentifier) ?? "",
                  Email: p.FindFirstValue(ClaimTypes.Email) ?? p.FindFirstValue("email"),
                  EmailVerified: string.Equals(p.FindFirstValue("email_verified"),"true", StringComparison.OrdinalIgnoreCase),
                  FirstName: p.FindFirstValue(ClaimTypes.GivenName)?? p.FindFirstValue("given_name"),
                  LastName:p.FindFirstValue(ClaimTypes.Surname)??p.FindFirstValue("family_name")
            );

            var result = await sender.Send(new LoginWithGoogleCommand(info),ct);

            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            if(result.IsError)
            {
                return Redirect($"{fornentUrl}/login?error={result.Errors.FirstOrDefault().Code}");
            }

            Response.SetAuthCookies(result.Value);

            return Redirect($"{fornentUrl}/home");



        }


    }
}
