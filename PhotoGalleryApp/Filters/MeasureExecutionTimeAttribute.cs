using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace PhotoGalleryApp.Filters
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class MeasureExecutionTimeAttribute : Attribute, IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(
            ActionExecutingContext context,
            ActionExecutionDelegate next)
        {
            var stopwatch = Stopwatch.StartNew();

            try
            {
                await next();
            }
            finally
            {
                stopwatch.Stop();

                var logger = context.HttpContext.RequestServices
                    .GetRequiredService<ILogger<MeasureExecutionTimeAttribute>>();

                var controllerName = context.RouteData.Values["controller"]?.ToString();
                var actionName = context.RouteData.Values["action"]?.ToString();

                logger.LogInformation(
                    "AOP Performance: {Controller}.{Action} executed in {ElapsedMilliseconds} ms",
                    controllerName,
                    actionName,
                    stopwatch.ElapsedMilliseconds);
            }
        }
    }
}