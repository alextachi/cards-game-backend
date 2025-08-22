namespace GameCard.Core.Common.DependencyInjection.Application.Interfaces
{
    public interface IServiceRegistrable
    {
        public void RegisterServices(IServiceCollection services);
        public Task OnServerStarted(IServiceProvider serviceProvider);
        public Task OnServerStopped() => Task.CompletedTask;
    }
}
