using GameCard.Core.SessionModule.Application.Interfaces;

namespace GameCard.Core.SessionModule.Presentation.Middleware
{
    public class SessionMiddleware
    {
        private readonly RequestDelegate _next;

        public SessionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ISessionManager sessionManager)
        {
            var token = context.Request.Cookies["player-session"]
                     ?? context.Request.Headers["X-Player-Session"];

            if (!string.IsNullOrEmpty(token) && sessionManager.ValidateSession(token))
            {
                var session = sessionManager.GetSession(token);
                if (session != null)
                {
                    context.Items["PlayerSession"] = session;
                    Console.WriteLine($"Session validated for player: {session.Name}");
                }
            }

            await _next(context);
        }
    }
}
