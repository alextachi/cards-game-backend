using GameCard.Core.SessionModule.Application.Interfaces;
using GameCard.Core.SessionModule.Domain.Entities;
using System.Collections.Concurrent;

namespace GameCard.Core.SessionModule.Application.Managers
{
    public class SessionManager : ISessionManager
    {
        private readonly ConcurrentDictionary<string, PlayerSession> _sessions = new();
        private readonly ILogger<SessionManager> _logger;

        public SessionManager(ILogger<SessionManager> logger)
        {
            _logger = logger;
        }

        public PlayerSession CreateSession(string playerName)
        {
            var session = new PlayerSession(playerName);

            if (_sessions.TryAdd(session.SessionToken, session))
            {
                _logger.LogInformation("Created session for player: {PlayerName}", playerName);
                return session;
            }

            throw new InvalidOperationException("Failed to create session");
        }

        public PlayerSession GetSession(string token)
        {
            Console.WriteLine($"[SessionManager]: Search session for token = {token}");
            foreach (var (key, sess) in _sessions) 
            {
                Console.WriteLine($"=== Session {key}:{sess.Name}");
            }

            if (string.IsNullOrEmpty(token))
            {
                _logger.LogWarning("GetSession called with null or empty token");
                return null;
            }

            if (_sessions.TryGetValue(token, out var session))
            {
                _logger.LogInformation("Session found for token: {Token}", token);
                return session;
            }

            _logger.LogWarning("Session not found for token: {Token}", token);
            return null;
        }

        public bool ValidateSession(string token)
        {
            if (_sessions.TryGetValue(token, out var session))
            {
                if (session.IsValid())
                    return true;

                _sessions.TryRemove(token, out _);
            }
            return false;
        }

        public void RemoveSession(string token)
        {
            _sessions.TryRemove(token, out _);
        }

        public void CleanupExpiredSessions()
        {
            var expiredSessions = _sessions.Values
                .Where(s => !s.IsValid())
                .ToList();

            foreach (var session in expiredSessions)
            {
                _sessions.TryRemove(session.SessionToken, out _);
            }

            _logger.LogInformation("Cleaned up {Count} expired sessions", expiredSessions.Count);
        }

        public PlayerSession GetSessionByConnectionId(string connectionId)
        {
            return _sessions.Values.FirstOrDefault(s => s.ConnectionId == connectionId);
        }

        public IEnumerable<PlayerSession> GetSessionsByPlayerIds(IEnumerable<Guid> playerIds)
        {
            return _sessions.Values.Where(s => playerIds.Contains(s.PlayerId));
        }
    }
}
