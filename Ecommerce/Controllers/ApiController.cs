using Ecommerce.Api.Contracts.Response;
using Ecommerce.Domain.Features.Result;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;



namespace Ecommerce.Api.Controllers
{

    [ApiController]
    public class ApiController:ControllerBase
    {
        protected ActionResult Problem(List<Error> Errors)
        {
            if (Errors.Count == 0)
            {
                return Problem();
            }

            if (Errors.All(x => x.Type == ErrorKind.Validation))
            {
                return ValidationProblem(Errors);
            }

            return Problem(Errors[0]);
        }


        private ObjectResult Problem(Error error)
        {
            var statusCode = error.Type switch
            {
                ErrorKind.Conflict => StatusCodes.Status409Conflict,
                ErrorKind.Validation => StatusCodes.Status400BadRequest,
                ErrorKind.NotFound => StatusCodes.Status404NotFound,
                ErrorKind.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorKind.Forbidden => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status500InternalServerError,
            };

            return Problem(statusCode: statusCode, title: error.Description);
        }


        private ActionResult ValidationProblem(List<Error> errors)
        {
            var modelStateDictionary = new ModelStateDictionary();

            errors.ForEach(e => modelStateDictionary.AddModelError(e.Code, e.Description));

            return ValidationProblem(modelStateDictionary);

        }


        protected ActionResult Success<T>(T data,string Message)
        {
            return Ok(new ApiResponse<T>
            {
                Success = true,
                Message = Message,
                Data = data
            });
        }

        protected ActionResult Success(string message)
        {
            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = message,
                Data = null
            });
        }

    }
}
