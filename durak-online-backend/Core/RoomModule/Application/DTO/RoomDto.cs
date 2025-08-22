using GameCard.Core.Game.Domain.Enums;

namespace GameCard.Core.RoomModule.Application.DTO
{
    public class RoomDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Code { get; set; }
        public int PlayersCount { get; set; }
        public GameType GameType { get; set; }
        public bool IsPrivate { get; set; }
    }
}
