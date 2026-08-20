using Microsoft.AspNetCore.Mvc;

namespace ToDoListTask.Api.ExceptionHandling
{
    public static class ErrorExtensions
    {
        public static IActionResult GetResponse(this Error error)
        {
            return error.Code switch
            {
                ApplicationErrorCodes.NotFound =>
                    new NotFoundObjectResult(error),

                ApplicationErrorCodes.Validation =>
                    new BadRequestObjectResult(error),

                ApplicationErrorCodes.Conflict =>
                    new ConflictObjectResult(error),

                ApplicationErrorCodes.ServerError =>
                    new ObjectResult(error)
                    {
                        StatusCode = StatusCodes.Status500InternalServerError
                    },

                _ =>
                    new BadRequestObjectResult(error)
            };
        }
    }
}
