using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using assignment5.Exceptions;

namespace assignment5.Filters
{
    public class CustomExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            if (context.Exception is CustomBadRequestException ex)
            {
                context.Result = new JsonResult(new { error = ex.Message })
                {
                    StatusCode = 400
                };
                context.ExceptionHandled = true;
            }
        }
    }
}
