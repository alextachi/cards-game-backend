using GameCard.Core.Game.Domain.DTO;
using GameCard.Core.Game.Domain.Enums;
using GameCard.Core.Game.Domain.Interfaces;

namespace GameCard.Core.Game.Domain.Entities.Games.Durak.Strategies
{
    public class TransferAttackStrategy : IPlayerActionStrategy
    {
        public ActionType ActionType => ActionType.TransferAttack;
        public void Execute(IGameSession session, PlayerAction action)
        {
            Console.WriteLine("[TransferAttackStrategy]");
            if (action.Type != ActionType.TransferAttack)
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

            if (session.IsValidTransfer(player, card))
            {
                session.TransferAttack(card);
                session.RemovePlayerCard(player.Id, card.Id);
                session.NextTurn();
            }
            else
            {
                throw new InvalidOperationException("Недопустимый перевод.");
            }
        }
    }
}
