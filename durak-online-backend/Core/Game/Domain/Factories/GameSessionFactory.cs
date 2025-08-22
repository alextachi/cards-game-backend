using GameCard.Core.Game.Domain.Entities.Games.Durak;
using GameCard.Core.Game.Domain.Enums;
using GameCard.Core.Game.Domain.Interfaces;
using GameCard.Core.PlayerModule.Domain.Entities;

namespace GameCard.Core.Game.Domain.Factories
{
    public class GameSessionFactory
    {
        private readonly IActionStrategyFactory _actionStrategyFactory;

        public GameSessionFactory(IActionStrategyFactory actionStrategyFactory)
        {
            _actionStrategyFactory = actionStrategyFactory;
        }

        public IGameSession CreateSession(Guid roomId, GameType type, IEnumerable<Player> players)
        {
            switch (type)
            {
                case GameType.DurakTransfer : case GameType.DurakThrowIn :
                    return new DurakGameSession(roomId, players, _actionStrategyFactory, type);
                default:
                    throw new NotSupportedException($"Game type {type} is not supported.");
            }
        }
    }
}
