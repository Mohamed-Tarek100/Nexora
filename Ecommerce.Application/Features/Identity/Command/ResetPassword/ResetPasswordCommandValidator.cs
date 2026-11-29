using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Command.ResetPassword
{
    public class ResetPasswordCommandValidator :AbstractValidator<ResetPasswordCommand>
    {
        public ResetPasswordCommandValidator()
        {
            RuleFor(x => x.Email)
               .NotEmpty()
               .WithMessage("can not be null");

            RuleFor(x => x.NewPassword)
                .NotEmpty()
                .WithMessage("Can not be null")
                .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{9,}$")
         .WithMessage("Password must be at least 9 characters and contain at least one uppercase letter, one lowercase letter, one digit, and one special character.");

            RuleFor(x => x.Code)
                .NotEmpty();
        }

    }
}
