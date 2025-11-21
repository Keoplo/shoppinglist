using Microsoft.Extensions.DependencyInjection;
using Shopping.List.Managers.Implementations;



namespace Shopping.List.Managers;

public static class ManagerServiceCollectionExtension
{
    public static IServiceCollection AddManagers(this IServiceCollection services)
    {
        services.AddScoped<IProductManager, ProductManager>();
        return services;
    }
}