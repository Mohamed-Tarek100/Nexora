using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Domain.Features.Result
{
    public readonly record struct Error
    {
        public Error(string code, String description, ErrorKind type)
        {
            Code = code;
            Description = description;
            Type = type;
        }

        public string Code { get; }
        public string Description { get; }
        public ErrorKind Type { get; }


        public static Error Failure(string code = nameof(Failure), string description = "General Failure")
            => new Error(code, description, ErrorKind.Failure);
        public static Error Unexpected(string code = nameof(Unexpected), string description = "Unexpected Error")
       => new(code, description, ErrorKind.Unexpected);

        public static Error Validation(string code = nameof(Validation), string description = "Validation Error")
        => new(code, description, ErrorKind.Validation);

        public static Error Conflict(string code = nameof(Conflict), string description = "Conflict Error")
        => new(code, description, ErrorKind.Conflict);

        public static Error NotFound(string code = nameof(NotFound), string description = "Not found error")
       => new(code, description, ErrorKind.NotFound);

        public static Error Unauthorized(string code = nameof(Unauthorized), string description = "Unauthorized error")
        => new(code, description, ErrorKind.Unauthorized);

        public static Error Forbidden(string code = nameof(Forbidden), string description = "Forbidden error")
         => new(code, description, ErrorKind.Forbidden);
        public static Error LockedOut(string code = nameof(LockedOut), string description = "Lockout error")
         => new(code, description, ErrorKind.LockedOut);

        public static Error Create(int type, string code, string description)
      => new(code, description, (ErrorKind)type);
    }
}
