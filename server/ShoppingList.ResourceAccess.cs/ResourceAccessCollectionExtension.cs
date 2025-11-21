using Microsoft.Extensions.DependencyInjection;
using ShoppingList.ResourceAccess.cs.Implementations;

namespace ShoppingList.ResourceAccess.cs;

public static class ResourceAccessCollectionExtension
{
    public static IServiceCollection AddResourceAccess(this IServiceCollection services)
    {
        services.AddScoped<IProductAccess, ProductAccess>();

        return services;
    }
}