using GameCard.Core.Game.Domain.Enums;

namespace GameCard.Core.Game.Domain.DTO
{
    public class PlayerAction
    {
        public Guid PlayerId { get; set; }
        public ActionType Type { get; set; }
        public object? Data { get; set; }
    }
}
