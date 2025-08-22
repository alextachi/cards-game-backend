using GameCard.Core.Game.Domain.Enums;

namespace GameCard.Core.Game.Domain.Interfaces
{
    public interface IActionStrategyFactory
    {
        IPlayerActionStrategy GetStrategy(ActionType type);
    }
}
