using GameCard.Core.Common.DependencyInjection.Application.Interfaces;
using GameCard.Core.Game.Domain.Factories;
using GameCard.Core.Game.Domain.Interfaces;

namespace GameCard.Core.Game
{
    public class GameModule : IServiceRegistrable
    {
        public Task OnServerStarted(IServiceProvider serviceProvider)
        {
            return Task.CompletedTask;
        }

        public void RegisterServices(IServiceCollection services)
        {
            services.AddSingleton<IActionStrategyFactory, PlayerActionStrategyFactory>();
            services.AddSingleton<GameSessionFactory>();
        }
    }
}
