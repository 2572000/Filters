using Microsoft.AspNetCore.Mvc.Filters;

namespace Filters.Filters.Action
{
    public class TrackActionTimeFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            //Before Action Execution
            Console.WriteLine("Track Action Time Filter Started");
            context.HttpContext.Items["ActionStartTime"] = DateTime.UtcNow;

            await next();
            //After Action Execution
            var startTime =(DateTime)context.HttpContext.Items["ActionStartTime"]!;
            var duration = DateTime.UtcNow - startTime;
            context.HttpContext.Response.Headers.Append("X-Action-Duration-Milliseconds", $"{duration.TotalMilliseconds}");
            Console.WriteLine($"Track Action Time Filter Ended {duration.TotalMilliseconds}ms");
        }
    }
}
