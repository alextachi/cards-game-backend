using GameCard.Core.Game.Domain.DTO;
using GameCard.Core.Game.Domain.Enums;
using GameCard.Core.Game.Domain.Interfaces;

namespace GameCard.Core.Game.Domain.Entities.Games.Durak.Strategies
{
    public class PassActionStrategy : IPlayerActionStrategy
    {
        public ActionType ActionType => ActionType.Pass;

        /// <summary>
        /// Выполняет логику паса. Проверяет, что действие совершает атакующий,
        /// и затем завершает раунд, передавая ход.
        /// </summary>
        /// <param name="session">Текущая игровая сессия.</param>
        /// <param name="action">Действие игрока.</param>
        public void Execute(IGameSession session, PlayerAction action)
        {
            Console.WriteLine("[PassActionStrategy]");
            if (session.GetCurrentDefenderId() == action.PlayerId)
            {
                Console.WriteLine("Защитник не может пасовать, он должен либо отбиться, либо забрать карты.");
                throw new InvalidOperationException("Защитник не может пасовать, он должен либо отбиться, либо забрать карты.");
            }

            session.PlayerPassesTurn(action.PlayerId);
            session.CheckAndEndTurn();
        }
    }
}
