using Microsoft.AspNetCore.Mvc.Filters;

namespace Filters.Filters.Action
{
    public class SampleActionFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            Console.WriteLine("Sample Action Filter Befor");
            await next();
            Console.WriteLine("Sample Action Filter After");
        }
    }
}
