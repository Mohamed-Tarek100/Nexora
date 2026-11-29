using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Domain.Features.Result
{
    public enum ErrorKind
    {
        Failure,
        Unexpected,
        Validation,
        Conflict,
        NotFound,
        Unauthorized,
        Forbidden,
        LockedOut
    }
}
