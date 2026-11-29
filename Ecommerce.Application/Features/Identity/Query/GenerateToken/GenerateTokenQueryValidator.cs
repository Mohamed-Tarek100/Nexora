using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Query.GenerateToken
{
    public class GenerateTokenQueryValidator:AbstractValidator<GenerateTokenQuery>
    {
        public GenerateTokenQueryValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email Is Required")
                .EmailAddress()
                .WithMessage("Must Be Valid Email");

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Password Is Required");
        }
    }
}
