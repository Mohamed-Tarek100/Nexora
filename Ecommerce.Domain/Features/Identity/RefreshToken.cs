using Ecommerce.Domain.Common;
using Ecommerce.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Ecommerce.Domain.Features.Identity
{
    public class RefreshToken:AuditableEntity
    {

        public string? Token { get;  }

        public string? UserId { get; }

        public DateTimeOffset ExpiresOnUtc { get; }

        public DateTime? RevokedAt { get; private set; }


        public bool IsRevoked => RevokedAt.HasValue;

        public bool IsExpired => DateTime.UtcNow >= ExpiresOnUtc;

        public bool IsActive => !IsRevoked && !IsExpired;


        private RefreshToken() { }


        private RefreshToken(Guid Id, string token,string userid, DateTimeOffset Expireonutc):base(Id)
        {
            Token= token;
            UserId= userid;
            ExpiresOnUtc= Expireonutc;
        }

        public static Result<RefreshToken> Create(Guid id , string token , string userid, DateTimeOffset Expireonutc)
        {

            if (id == Guid.Empty)
            {
                return RefreshTokenErrors.IdIsRequired;
            }
            if (string.IsNullOrWhiteSpace(token))
            {
                return RefreshTokenErrors.TokenRequired;
            }

            if (string.IsNullOrWhiteSpace(userid))
            {
                return RefreshTokenErrors.UserIdRequired;
            }

            if (Expireonutc <= DateTimeOffset.UtcNow)
            {
                return RefreshTokenErrors.ExpiryInvalid;
            }

            return new RefreshToken(id, token, userid, Expireonutc);
        }

        public void RevokeRefreshToken()
        {
            RevokedAt= DateTime.UtcNow;

        }


    }
}
