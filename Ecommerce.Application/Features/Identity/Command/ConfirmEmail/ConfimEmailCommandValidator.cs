using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Command.ConfirmEmail
{
    public class ConfimEmailCommandValidator:AbstractValidator<ConfimEmailCommand>
    {
        public ConfimEmailCommandValidator()
        {
            RuleFor(x => x.UserId)
                 .NotEmpty()
                 .WithMessage("User Id Can not Be Empty");

            RuleFor(x => x.Code)
                .NotEmpty()
                .WithMessage("Code Can not Be Empty");
        }
    }
}
