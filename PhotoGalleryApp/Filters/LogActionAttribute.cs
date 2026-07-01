using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PhotoGalleryApp.Services.Logging;

namespace PhotoGalleryApp.Filters
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class LogActionAttribute : Attribute, IAsyncActionFilter
    {
        private readonly string _operation;
        private readonly string _entityName;

        public LogActionAttribute(string operation, string entityName)
        {
            _operation = operation;
            _entityName = entityName;
        }

        public async Task OnActionExecutionAsync(
            ActionExecutingContext context,
            ActionExecutionDelegate next)
        {
            var executedContext = await next();

            if (!ShouldLog(executedContext))
            {
                return;
            }

            var actionLogger = context.HttpContext.RequestServices
                .GetRequiredService<IActionLogger>();

            string? entityId = null;

            if (context.ActionArguments.TryGetValue("id", out var idValue) && idValue != null)
            {
                entityId = idValue.ToString();
            }

            await actionLogger.LogAsync(_operation, _entityName, entityId);
        }

        private static bool ShouldLog(ActionExecutedContext context)
        {
            if (context.Exception != null && !context.ExceptionHandled)
            {
                return false;
            }

            return context.Result switch
            {
                StatusCodeResult statusCodeResult when statusCodeResult.StatusCode >= 400 => false,
                ObjectResult objectResult when objectResult.StatusCode >= 400 => false,
                ForbidResult => false,
                UnauthorizedResult => false,
                ChallengeResult => false,
                _ => true
            };
        }
    }
}