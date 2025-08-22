using GameCard.Core.Game.Domain.Enums;
using GameCard.Core.Game.Domain.Interfaces;

namespace GameCard.Core.Game.Domain.Factories
{
    public class PlayerActionStrategyFactory : IActionStrategyFactory
    {
        private readonly Dictionary<ActionType, IPlayerActionStrategy> _strategies = new();

        public PlayerActionStrategyFactory()
        {
            RegisterStrategies();
        }

        private void RegisterStrategies()
        {
            var assembly = typeof(IPlayerActionStrategy).Assembly;

            var strategyTypes = assembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && typeof(IPlayerActionStrategy).IsAssignableFrom(t));

            foreach (var type in strategyTypes)
            {
                var strategy = (IPlayerActionStrategy)Activator.CreateInstance(type)!;
                if (_strategies.ContainsKey(strategy.ActionType))
                {
                    throw new InvalidOperationException($"Duplicate strategy found for action type: {strategy.ActionType}");
                }
                _strategies.Add(strategy.ActionType, strategy);
            }

            Console.WriteLine($"[PlayerActionStrategyFactory]: Registered '{_strategies.Count}' strategies");
        }

        public IPlayerActionStrategy GetStrategy(ActionType actionType)
        {
            if (_strategies.TryGetValue(actionType, out var strategy))
            {
                Console.WriteLine($"[PlayerActionStrategyFactory]: Returnint strategy for action '{strategy.ActionType}'");
                return strategy;
            }

            throw new ArgumentException($"No strategy found for action type: {actionType}", nameof(actionType));
        }
    }

}
