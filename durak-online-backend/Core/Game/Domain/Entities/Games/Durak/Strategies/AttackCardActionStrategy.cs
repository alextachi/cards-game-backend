using GameCard.Core.Game.Domain.DTO;
using GameCard.Core.Game.Domain.Enums;
using GameCard.Core.Game.Domain.Interfaces;

namespace GameCard.Core.Game.Domain.Entities.Games.Durak.Strategies
{
    public class AttackCardActionStrategy : IPlayerActionStrategy
    {
        public ActionType ActionType => ActionType.AttackCard;

        public void Execute(IGameSession session, PlayerAction action)
        {
            Console.WriteLine("[AttackCardActionStrategy]");

            if (session.GetCurrentDefenderId() != action.PlayerId)
            {
                throw new InvalidOperationException("Этот игрок не является защитником.");
            }

            if (action.Type != ActionType.AttackCard)
            {
                throw new ArgumentException("Неверный тип действия для этой стратегии.");
            }

            if (action.Data is not AttackCardData data)
            {
                throw new ArgumentException("Неверный формат данных действия.");
            }

            var player = session.GetPlayer(action.PlayerId);
            var defendingCard = session.GetPlayerCard(action.PlayerId, data.DefendingCardId);
            var cardPair = ((DurakGameSession)session).GetCardsOnTable().FirstOrDefault(p => p.AttackingCard.Id == data.AttackingCardId);

            if (defendingCard == null || cardPair == null)
            {
                throw new InvalidOperationException("Одна или обе карты не найдены.");
            }

            if (session.IsValidMove(player, defendingCard, ActionType.AttackCard, cardPair.AttackingCard.Id))
            {
                ((DurakGameSession)session).AttackCardOnTable(cardPair.AttackingCard.Id, defendingCard);
                session.RemovePlayerCard(player.Id, defendingCard.Id);
                Console.WriteLine($"Карта {defendingCard.Rank} {defendingCard.Suit} успешно отбила карту {cardPair.AttackingCard.Rank} {cardPair.AttackingCard.Suit}.");
            }
            else
            {
                throw new InvalidOperationException("Недопустимая карта для отбоя.");
            }
        }
    }
}
