using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Ecommerce.Domain.Features.Result.Abstractions
{
    public interface IResult
    {
        List<Error> Errors { get; }
        bool IsSuccess { get; }


    }

    public interface IResult<TValue> : IResult
    {
        TValue Value { get; }
    }
}
