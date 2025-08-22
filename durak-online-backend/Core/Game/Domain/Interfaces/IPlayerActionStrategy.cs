using GameCard.Core.Game.Domain.DTO;
using GameCard.Core.Game.Domain.Enums;

namespace GameCard.Core.Game.Domain.Interfaces
{
    public interface IPlayerActionStrategy
    {
        ActionType ActionType { get; }
        void Execute(IGameSession session, PlayerAction action);
    }
}
