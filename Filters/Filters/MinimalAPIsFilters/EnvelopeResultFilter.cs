
using Microsoft.AspNetCore.Mvc;

namespace Filters.Filters.MinimalAPIsFilters
{
    public class EnvelopeResultFilter : IEndpointFilter
    {
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var result= await next(context);

            return Results.Json(new
            {
                Success = true,
                Data = result
            });
        }
    }
}
