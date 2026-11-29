using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Infrastructure.Errors
{
    public static class InfrastructureErrors
    {
        public static Domain.Features.Result.Error InvalidCode =>Domain.Features.Result.Error.Validation(
       "Confirm Email.code.Invalid",
       "Verfication Code Is Invalid.");
        public static Domain.Features.Result.Error InvalidCodeForResetPassword =>Domain.Features.Result.Error.Validation(
       "Reset Password.code.Invalid",
       "Code Is Invalid.");

        public static Domain.Features.Result.Error LockOut =>Domain.Features.Result.Error.Failure(
       "Signin.Failed",
       "Your Account is Locked Out Temp.");
        public static Domain.Features.Result.Error EmailNotConfirmed =>Domain.Features.Result.Error.Conflict(
       "Forget Password . Go Wrong",
       "Your Email Is Not Confirmed.");
        public static Domain.Features.Result.Error GoogleAuhtenticatedFailed =>Domain.Features.Result.Error.Failure(
       "Google . Authentication . Failed",
       "Your Google Authentocation Failed !.");
        public static Domain.Features.Result.Error CreatedUserFailed =>Domain.Features.Result.Error.Failure(
       "User .Creataion . Failed",
       "Create User Failed !.");
        public static Domain.Features.Result.Error LinkedFailed =>Domain.Features.Result.Error.Failure(
       "Account . Failed",
       "Linked Betwwen Google and your account Failed!.");
        public static Domain.Features.Result.Error AccountLockedout =>Domain.Features.Result.Error.LockedOut(
       "Account . Locked out",
       "Your Account Is Locked out !.");




    }
}
