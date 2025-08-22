using GameCard.Core.SessionModule.Application.Interfaces;
using GameCard.Core.SessionModule.Domain.Entities;
using Microsoft.AspNetCore.SignalR;

namespace GameCard.Core.Common.Hubs.Presentation
{
    public abstract class BaseHub<T> : Hub<T> where T : class
    {
        protected readonly ISessionManager SessionManager;
        private const string SessionKey = "PlayerSession";

        public BaseHub(ISessionManager sessionManager)
        {
            SessionManager = sessionManager;
        }

        public override async Task OnConnectedAsync()
        {
            var httpContext = Context.GetHttpContext();
            var token = httpContext?.Request.Query["access_token"].ToString()
                     ?? httpContext?.Request.Headers["Authorization"].ToString()?.Replace("Bearer ", "")
                     ?? httpContext?.Request.Cookies["player-session"];

            Console.WriteLine($"Connecting with token {token}");

            if (!string.IsNullOrEmpty(token))
            {
                var session = SessionManager.GetSession(token);
                if (session != null)
                {
                    Context.Items[SessionKey] = session;
                    session.ConnectionId = Context.ConnectionId;
                    await Groups.AddToGroupAsync(Context.ConnectionId, session.PlayerId.ToString());
                    Console.WriteLine($"Player {session.Name} connected.");
                    return;
                }
            }

            Console.WriteLine("No valid session token provided. Disconnecting client.");
            Context.Abort();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var connectionId = this.Context.ConnectionId;
            var session = SessionManager.GetSessionByConnectionId(connectionId);

            if (session != null)
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, session.PlayerId.ToString());
                Console.WriteLine($"Player {session.Name} disconnected.");

                if (Context.Items.ContainsKey(SessionKey))
                {
                    Context.Items.Remove(SessionKey);
                }
            }

            await base.OnDisconnectedAsync(exception);
        }

        //protected PlayerSession? GetPlayerSession()
        //{
        //    var connectionId = this.Context.ConnectionId;
        //    var session = SessionManager.GetSessionByConnectionId(connectionId);

        //    return session;
        //}
        protected PlayerSession? GetPlayerSession()
        {
            if (Context.Items.TryGetValue(SessionKey, out var sessionObject))
            {
                return sessionObject as PlayerSession;
            }
            return null;
        }
    }
}
