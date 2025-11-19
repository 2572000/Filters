
namespace Filters.Filters.MinimalAPIsFilters
{
    public class TrackTimeFilter : IEndpointFilter
    {
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {

            var start = DateTime.UtcNow;

            var result = await next(context);

            var duration=DateTime.UtcNow - start;

            context.HttpContext.Response.Headers.Append("X-Action-Duration", $"{duration.TotalMicroseconds}ms");

            return result;
        }
    }
}
