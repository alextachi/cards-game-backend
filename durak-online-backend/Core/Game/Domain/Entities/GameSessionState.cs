using GameCard.Core.Game.Domain.Enums;

namespace GameCard.Core.Game.Domain.Entities
{
    public abstract class GameSessionState
    {
        public Guid SessionId { get; set; }
        public Guid CurrentTurnPlayerId { get; set; }
        public GameState Status { get; set; }
    }
}
