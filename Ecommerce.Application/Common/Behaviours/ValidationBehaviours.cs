using System;
using System.Collections.Generic;
using System.Text;
using Ecommerce.Domain.Features.Result;
using Ecommerce.Domain.Features.Result.Abstractions;
using FluentValidation;
using MediatR;

namespace Ecommerce.Application.Common.Behaviours
{
    public class ValidationBehaviours<TRequest, TResponse>(IValidator<TRequest>? validator = null)
        : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
        where TResponse : IResult
    {
        private readonly IValidator<TRequest>? _validator = validator;

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if(_validator is null)
            {
                return await next(cancellationToken);
            }

            var validationResult=await _validator.ValidateAsync(request, cancellationToken);

            if(validationResult.IsValid)
            {
                return await next(cancellationToken);
            }

            var errors = validationResult.Errors
               .ConvertAll(error => Error.Validation(
                   code: error.PropertyName,
                   description: error.ErrorMessage));

            return (dynamic)errors;


            
        }
    }
}
