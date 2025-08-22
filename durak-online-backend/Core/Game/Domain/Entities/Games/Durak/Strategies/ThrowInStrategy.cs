using GameCard.Core.Game.Domain.DTO;
using GameCard.Core.Game.Domain.Enums;
using GameCard.Core.Game.Domain.Interfaces;

namespace GameCard.Core.Game.Domain.Entities.Games.Durak.Strategies
{
    /// <summary>
    /// Стратегия для обработки действия игрока "Подкинуть карту".
    /// </summary>
    public class ThrowInActionStrategy : IPlayerActionStrategy
    {
        public ActionType ActionType => ActionType.ThrowIn;

        /// <summary>
        /// Выполняет логику подкидывания карты в игровой сессии.
        /// </summary>
        /// <param name="session">Текущая игровая сессия.</param>
        /// <param name="action">Действие игрока.</param>
        public void Execute(IGameSession session, PlayerAction action)
        {
            Console.WriteLine("[ThrowInActionStrategy]");
            if (action.Type != ActionType.ThrowIn)
            {
                throw new ArgumentException("Неверный тип действия для данной стратегии.");
            }

            if (action.Data is not ThrowInCardData data)
            {
                throw new ArgumentException("Неверный формат данных действия.");
            }

            var player = session.GetPlayer(action.PlayerId);
            if (player == null)
            {
                throw new InvalidOperationException("Игрок не найден в сессии.");
            }

            var cardToThrowIn = session.GetPlayerCard(player.Id, data.CardId);
            if (cardToThrowIn == null)
            {
                throw new InvalidOperationException("Карта не найдена в руке игрока.");
            }

            if (session is not DurakGameSession durakSession)
            {
                throw new InvalidOperationException("Неверный тип игровой сессии для этой стратегии.");
            }

            if (durakSession.CanThrowInCard(player, cardToThrowIn))
            {
                durakSession.ThrowInCard(player, cardToThrowIn);
                durakSession.RemovePlayerCard(player.Id, cardToThrowIn.Id);
            }
            else
            {
                throw new InvalidOperationException("Нельзя подкинуть эту карту. Ее ранг не соответствует картам на столе.");
            }
        }
    }
}
