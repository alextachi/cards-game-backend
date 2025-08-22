using GameCard.Core.SessionModule.Domain.Entities;

namespace GameCard.Core.SessionModule.Presentation.Extensions
{
    public static class SessionExtensions
    {
        public static PlayerSession GetPlayerSession(this HttpContext context)
        {
            return context.Items["PlayerSession"] as PlayerSession;
        }

        public static Guid? GetPlayerId(this HttpContext context)
        {
            return context.GetPlayerSession()?.PlayerId;
        }

        public static string GetPlayerName(this HttpContext context)
        {
            return context.GetPlayerSession()?.Name;
        }
    }
}
