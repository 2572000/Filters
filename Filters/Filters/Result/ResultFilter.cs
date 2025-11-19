using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Filters.Filters.Result
{
    public class ResultFilter : IAsyncResultFilter
    {
        public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
        {
            // Check if the result coming from the action is an ObjectResult (e.g., Ok(), BadRequest(), NotFound())
            // and also has a non-null Value
            if (context.Result is ObjectResult objectResult && objectResult.Value != null)
            {
                // Create a unified response wrapper containing Success + Data
                var wrappedResult = new
                {
                    Success = true,              // Indicates the operation was successful
                    Data = objectResult.Value    // The original value returned by the controller
                };

                // Replace the original result with a new JsonResult using the unified response format
                context.Result = new JsonResult(wrappedResult)
                {
                    StatusCode = objectResult.StatusCode // Preserve the original status code
                };
            }

            // Continue executing the rest of the pipeline after this filter
            await next();
        }

    }
}
