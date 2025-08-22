using GameCard.Core.Game.Domain.Enums;
using GameCard.Core.PlayerModule.Domain.Entities;
using GameCard.Core.RoomModule.Domain.Enums;

namespace GameCard.Core.RoomModule.Domain.Entities
{
    public class Room
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public string Code { get; private set; }
        public RoomStatus Status { get; private set; }
        public int MaxPlayers { get; private set; }
        public bool IsPrivate { get; private set; }
        public Player Owner { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public GameType GameType { get; private set; }

        private readonly List<Player> _players = new();
        public IReadOnlyList<Player> Players => _players.AsReadOnly();

        public Room(string name, GameType type, Player owner, int maxPlayers = 4, bool isPrivate = false)
        {
            Id = Guid.NewGuid();
            GameType = type;
            Name = name;
            Code = GenerateRoomCode();
            Status = RoomStatus.Waiting;
            MaxPlayers = maxPlayers;
            Owner = owner;
            CreatedAt = DateTime.UtcNow;

            _players.Add(owner);
            IsPrivate = isPrivate;
        }

        public bool AddPlayer(Player player)
        {
            if (_players.Count >= MaxPlayers || Status != RoomStatus.Waiting)
                return false;

            if (_players.Find(p => p.Id == player.Id) != null)
                return false;

            _players.Add(player);
            return true;
        }

        public bool RemovePlayer(Guid playerId)
        {
            var player = _players.FirstOrDefault(p => p.Id == playerId);
            if (player != null)
            {
                _players.Remove(player);
                return true;
            }
            return false;
        }

        public void StartGame()
        {
            if (_players.Count >= 2 && Status == RoomStatus.Waiting)
            {
                Status = RoomStatus.InProgress;
            }
        }

        public void EndGame()
        {
            Status = RoomStatus.Completed;
        }

        private static string GenerateRoomCode()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, 6)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
