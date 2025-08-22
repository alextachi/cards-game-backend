using GameCard.Core.Common.DependencyInjection.Application.Interfaces;
using System.Reflection;

namespace GameCard.Core.Common.DependencyInjection.Application.Managers
{
    public static class DependencyManager
    {
        private static List<IServiceRegistrable> _registrableInstances = new();

        public static void ConfigureServices(IServiceCollection services)
        {
            var registrableTypes = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => typeof(IServiceRegistrable).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
                .ToList();

            _registrableInstances = new List<IServiceRegistrable>();

            foreach (var type in registrableTypes)
            {
                var instance = (IServiceRegistrable)Activator.CreateInstance(type)!;
                instance.RegisterServices(services);
                _registrableInstances.Add(instance);
                Console.WriteLine($" - {type.Name} -> RegisterServices выполнен");
            }

            Console.WriteLine($"Зарегистрировано модулей: {_registrableInstances.Count} / {registrableTypes.Count}");
        }

        public static void InitializeModules(IServiceProvider serviceProvider)
        {
            _ = Task.Run(async () =>
            {
                try
                {
                    foreach (var instance in _registrableInstances)
                    {
                        await instance.OnServerStarted(serviceProvider);
                    }
                    Console.WriteLine("Все модули успешно инициализированы");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при инициализации модулей: {ex.Message}");
                }
            });
        }
    }
}
