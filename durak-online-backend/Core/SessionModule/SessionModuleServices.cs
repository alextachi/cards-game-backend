using GameCard.Core.Common.DependencyInjection.Application.Interfaces;
using GameCard.Core.SessionModule.Application.Interfaces;
using GameCard.Core.SessionModule.Application.Managers;
using GameCard.Core.SessionModule.Presentation.Middleware;

namespace GameCard.Core.SessionModule
{
    public class SessionModuleServices : IServiceRegistrable
    {
        public void RegisterServices(IServiceCollection services)
        {
            services.AddSingleton<ISessionManager, SessionManager>();
            Console.WriteLine("SessionModule services registered");
        }

        public Task OnServerStarted(IServiceProvider serviceProvider)
        {
            // Фоновая задача для очистки сессий
            var sessionManager = serviceProvider.GetService<ISessionManager>();
            _ = Task.Run(async () =>
            {
                while (true)
                {
                    await Task.Delay(TimeSpan.FromHours(1));
                    sessionManager?.CleanupExpiredSessions();
                }
            });

            return Task.CompletedTask;
        }
    }
}
