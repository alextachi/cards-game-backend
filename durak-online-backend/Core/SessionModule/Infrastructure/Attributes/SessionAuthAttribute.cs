using GameCard.Core.SessionModule.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GameCard.Core.SessionModule.Infrastructure.Attributes
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class SessionAuthAttribute : Attribute, IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var httpContext = context.HttpContext;
            var token = httpContext.Request.Cookies["player-session"];

            if (string.IsNullOrEmpty(token))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            var sessionManager = httpContext.RequestServices.GetService<ISessionManager>();

            if (sessionManager == null || !sessionManager.ValidateSession(token))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            var session = sessionManager.GetSession(token);
            httpContext.Items["PlayerSession"] = session;

            await next();
        }
    }
}
