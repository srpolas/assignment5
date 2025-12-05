using Microsoft.AspNetCore.Mvc.Filters;

namespace assignment5.Filters
{
    public class CustomHeaderActionFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            // No-op
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            if (context.HttpContext.Response.StatusCode >= 200 && context.HttpContext.Response.StatusCode < 300)
            {
                context.HttpContext.Response.Headers.Add("X-Custom-Header", "MyHeaderValue");
            }
        }
    }
}
