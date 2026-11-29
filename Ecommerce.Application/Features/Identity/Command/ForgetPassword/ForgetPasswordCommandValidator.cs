using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Command.ForgetPassword
{
    public class ForgetPasswordCommandValidator:AbstractValidator<ForgetPasswordCommand>
    {
        public ForgetPasswordCommandValidator()
        {
            RuleFor(x => x.Email)
               .NotEmpty()
               .WithMessage("Email Is Required");
        }
    }
}
