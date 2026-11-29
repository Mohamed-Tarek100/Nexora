using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Common.Errors
{
    public static class ApplicationErrors
    {

        public static readonly Domain.Features.Result.Error UserNotFound = Domain.Features.Result.Error.NotFound(
            code: "Auth.User.NotFound",
            description: "User not found.");

        public static readonly Domain.Features.Result.Error ExpiredAccessTokenInvalid = Domain.Features.Result.Error.Conflict(
            code: "Auth.ExpiredAccessToken.Invalid",
            description: "Expired access token is not valid.");
        public static readonly Domain.Features.Result.Error InvalidCreadintials = Domain.Features.Result.Error.Conflict(
            code: "Auth.RefreshToken.Invalid",
            description: "Invalid Creadentials for Auhtentication.");
        public static readonly Domain.Features.Result.Error RefreshTokenExpired = Domain.Features.Result.Error.Conflict(
            code: "Auth.RefreshToken.Invalid",
            description: " Refresh Token Expired or Revoked.");

    }
}
