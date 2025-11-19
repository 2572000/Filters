using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Filters.Filters.Action
{
    public class CheckRequestTimeFilter:ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // منع تنفيذ الأكشن بعد منتصف الليل
            if (DateTime.Now.Hour >= 0 && DateTime.Now.Hour < 6)
            {
                context.Result = new BadRequestObjectResult("Requests are not allowed after midnight.");
                return; // مهم جداً — يمنع تنفيذ الأكشن
            }

            // لو الوقت مسموح → كمل على الأكشن
            await next();
        }
    }
}
