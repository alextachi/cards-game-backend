using GameCard.Core.Game.Domain.DTO;
using GameCard.Core.Game.Domain.Enums;
using GameCard.Core.Game.Domain.Interfaces;

namespace GameCard.Core.Game.Domain.Entities.Games.Durak.Strategies
{
    public class TakeCardsActionStrategy : IPlayerActionStrategy
    {
        public ActionType ActionType => ActionType.TakeCards;

        public void Execute(IGameSession session, PlayerAction action)
        {
            Console.WriteLine("[TakeCardsActionStrategy]");

            if (action.Type != ActionType.TakeCards)
            {
                Console.WriteLine("Неверный тип действия для этой стратегии.");
                throw new ArgumentException("Неверный тип действия для этой стратегии.");
            }

            var player = session.GetPlayer(action.PlayerId);

            if (session.GetCurrentDefenderId() != player.Id)
            {
                Console.WriteLine("Только защищающийся игрок может забрать карты.");
                throw new InvalidOperationException("Только защищающийся игрок может забрать карты.");
            }

            if (session.AreAllCardsBeaten())
            {
                Console.WriteLine("Нельзя забрать карты, так как все они отбиты.");
                throw new InvalidOperationException("Нельзя забрать карты, так как все они отбиты.");
            }

            session.TakeAllCardsFromTable(player);
            session.DrawCardsToPlayers();
            session.NextTurn();
        }
    }
}
