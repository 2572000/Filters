using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Filters.Filters.Exception
{
    public class GlobelExceptionFilter : IAsyncExceptionFilter
    {
        public Task OnExceptionAsync(ExceptionContext context)
        {
            // Create a ProblemDetails object that represents a standardized error response
            var problemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError, // Set the HTTP status code to 500
                Title = "An unexpected error occurred!",            // Short, user-friendly error message
                Detail = context.Exception.Message                  // The actual exception message for debugging
            };

            // Replace the result with an ObjectResult containing the ProblemDetails
            context.Result = new ObjectResult(problemDetails)
            {
                StatusCode = problemDetails.Status // Make sure the response uses the same status code
            };

            // Mark the task as completed since no async work is done
            return Task.CompletedTask;
        }
    }

}
