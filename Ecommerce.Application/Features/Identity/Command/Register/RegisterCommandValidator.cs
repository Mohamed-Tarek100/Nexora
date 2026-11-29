using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Command.Register
{
    public class RegisterCommandValidator:AbstractValidator<RegisterCommand>
    {
        public RegisterCommandValidator()
        {
            RuleFor(x => x.Email)
    .NotEmpty()
        .WithMessage("Email is required.")
    .EmailAddress()
        .WithMessage("Please enter a valid email address.");

            RuleFor(x => x.Password)
     .NotEmpty()
         .WithMessage("Password is required.")
     .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{9,}$")
         .WithMessage("Password must be at least 9 characters and contain at least one uppercase letter, one lowercase letter, one digit, and one special character.");


            RuleFor(c => c.FirstName)
                .NotEmpty()
                    .WithMessage("First name is required.");

            RuleFor(z => z.LastName)
                .NotEmpty()
                    .WithMessage("Last name is required.");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty()
                .WithMessage("Confirm Password Required")
                .Equal(x => x.Password)
                .WithMessage("Password And Confirm Password Must Be Equal");


        }
    }
}
