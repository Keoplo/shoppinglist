using Microsoft.Extensions.DependencyInjection;
using ShoppingList.Resources.Actions.Products;
using ShoppingList.Resources.AlbertHeijnApi.Implementations;

namespace ShoppingList.Resources.AlbertHeijnApi;

public static class AhApiRegistration
{
    public static IServiceCollection AddAhApiResources(this IServiceCollection services)
    {
        services.AddScoped<IGetProducts, GetProducts>();
        return services;
    }
    
}