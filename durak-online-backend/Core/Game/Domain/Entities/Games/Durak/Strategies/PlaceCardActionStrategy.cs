using GameCard.Core.Game.Domain.DTO;
using GameCard.Core.Game.Domain.Enums;
using GameCard.Core.Game.Domain.Interfaces;

namespace GameCard.Core.Game.Domain.Entities.Games.Durak.Strategies
{
    public class PlaceCardActionStrategy : IPlayerActionStrategy
    {
        public ActionType ActionType => ActionType.PlaceCard;

        public void Execute(IGameSession session, PlayerAction action)
        {
            Console.WriteLine("[PlaceCardActionStrategy]");
            if (action.Type != ActionType.PlaceCard)
            {
                throw new ArgumentException("Неверный тип действия для этой стратегии.");
            }

            if (action.Data is not PlaceCardData data)
            {
                throw new ArgumentException("Неверный формат данных действия.");
            }

            var player = session.GetPlayer(action.PlayerId);
            var card = session.GetPlayerCard(action.PlayerId, data.CardId);

            if (card == null)
            {
                throw new InvalidOperationException("Карта не найдена в руке игрока.");
            }

            if (session.IsValidMove(player, card, ActionType.PlaceCard))
            {
                session.PlaceCardOnTable(card);
                session.RemovePlayerCard(player.Id, card.Id);
            }
            else
            {
                throw new InvalidOperationException("Недопустимая карта для подкидывания.");
            }
        }
    }

}
