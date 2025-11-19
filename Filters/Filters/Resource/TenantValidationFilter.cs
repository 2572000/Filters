using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Filters.Filters.Resource
{
    public class TenantValidationFilter(IConfiguration config) : IAsyncResourceFilter
    {
        public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
        {
            var tenantId=context.HttpContext.Request.Headers["tenantId"].ToString();
            var apiKey=context.HttpContext.Request.Headers["x-api-key"].ToString();

            var expectedKey = config[$"Tenants:{tenantId}:apiKey"];

            if (string.IsNullOrEmpty(expectedKey) || expectedKey != apiKey)
            {
                context.HttpContext.Response.StatusCode = 401; // Unauthorized
                context.Result=new UnauthorizedResult();
                return;
            }

            await next();
        }
    }
}
