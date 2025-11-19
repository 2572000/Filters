using Microsoft.AspNetCore.Mvc.Filters;

namespace Filters.Filters.Action
{
    //[AttributeUsage(AttributeTargets.Method|AttributeTargets.Class)]
    public class TrackActionTimeFilterV3 : ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            Console.WriteLine("Track Action Time Filter Started");
            context.HttpContext.Items["ActionStartTime"] = DateTime.UtcNow;
            await next();
            var startTime = (DateTime)context.HttpContext.Items["ActionStartTime"]!;
            var duration = DateTime.UtcNow - startTime;
            context.HttpContext.Response.Headers.Append("X-Action-Duration-Milliseconds", $"{duration.TotalMilliseconds}");
            Console.WriteLine($"Track Action Time Filter Ended {duration.TotalMilliseconds}ms");
        }
    }
}
