using GameCard.Core.SessionModule.Domain.Entities;

namespace GameCard.Core.SessionModule.Application.Interfaces
{
    public interface ISessionManager
    {
        PlayerSession CreateSession(string playerName);
        PlayerSession GetSession(string token);
        bool ValidateSession(string token);
        void RemoveSession(string token);
        void CleanupExpiredSessions();
        PlayerSession GetSessionByConnectionId(string connectionId);
        IEnumerable<PlayerSession> GetSessionsByPlayerIds(IEnumerable<Guid> playerIds);
    }
}
