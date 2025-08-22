using GameCard.Core.Game.Domain.Entities;
using GameCard.Core.PlayerModule.Domain.Entities;

namespace GameCard.Core.Game.Application.Interfaces
{
    [Obsolete]
    public interface IGameEngine
    {
        void InitializeGame(Guid roomId, List<Player> players);
        void PlayCard(Guid playerId, string cardId);
        Player GetCurrentPlayer();
        bool IsGameOver();
        List<Card> GetPlayerHand(Guid playerId);
    }
}
