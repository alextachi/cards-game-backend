using GameCard.Core.PlayerModule.Domain.Entities;

namespace GameCard.Core.Game.Application.Interfaces
{
    public interface ICardGameService
    {
        void CreateGame(Guid roomId, List<Player> players);

    }
}
