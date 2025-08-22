using GameCard.Core.Common.DependencyInjection.Application.Interfaces;
using GameCard.Core.RoomModule.Application.Interfaces;
using GameCard.Core.RoomModule.Application.Managers;

namespace GameCard.Core.RoomModule
{
    public class RoomModuleServices : IServiceRegistrable
    {
        public Task OnServerStarted(IServiceProvider serviceProvider)
        {
            // Фоновая задача для очистки комнат
            var roomManager = serviceProvider.GetService<IRoomManager>();
            _ = Task.Run(async () =>
            {
                while (true)
                {
                    await Task.Delay(TimeSpan.FromMinutes(5));
                    roomManager?.CleanupOldRooms();
                }
            });

            return Task.CompletedTask;
        }

        public void RegisterServices(IServiceCollection services)
        {
            services.AddSingleton<IRoomManager, RoomManager>();
        }
    }
}
