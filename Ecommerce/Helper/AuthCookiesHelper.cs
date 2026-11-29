using Ecommerce.Application.Features.Identity;

namespace Ecommerce.Api.Helper
{
    public static class AuthCookiesHelper
    {
        public const string AccessTokenCookie = "access-token";
        public const string RefreshTokenCookie = "refresh-token";


        public static void SetAuthCookies(this HttpResponse response, TokenResponse token)
        {
            response.Cookies.Append(AccessTokenCookie, token.AccessToken!, BuildOptions("/", DateTime.UtcNow.AddMinutes(15)));

            response.Cookies.Append(RefreshTokenCookie, token.RefreshToken!, BuildOptions("/", DateTime.UtcNow.AddDays(7)));

        }

        public static void ClearAuthCookies(this HttpResponse response)
        {
            response.Cookies.Delete(AccessTokenCookie, BuildOptions("/"));
            response.Cookies.Delete(RefreshTokenCookie, BuildOptions("/"));
        }
        


        private static CookieOptions BuildOptions(string path, DateTime? expiresUtc = null) => new()
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Path = path,
            Expires = expiresUtc.HasValue
                ? new DateTimeOffset(DateTime.SpecifyKind(expiresUtc.Value, DateTimeKind.Utc))
                : null
        };
    }
}
