namespace GameCard.Core.SessionModule.Domain.Entities
{
    public class PlayerSession
    {
        public Guid PlayerId { get; set; }
        public string Name { get; set; }
        public string SessionToken { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public string ConnectionId { get; set; }

        public PlayerSession(string name, TimeSpan? expiration = null)
        {
            PlayerId = Guid.NewGuid();
            Name = name;
            SessionToken = GenerateToken();
            CreatedAt = DateTime.UtcNow;
            ExpiresAt = DateTime.UtcNow.Add(expiration ?? TimeSpan.FromDays(7));
        }

        public bool IsValid() => DateTime.UtcNow < ExpiresAt;

        private static string GenerateToken()
        {
            return Convert.ToBase64String(Guid.NewGuid().ToByteArray())
                .Replace("+", "").Replace("/", "").Replace("=", "");
        }
    }
}
