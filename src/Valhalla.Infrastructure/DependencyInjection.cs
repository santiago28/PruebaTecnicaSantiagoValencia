using Microsoft.Extensions.DependencyInjection;
using Valhalla.Application.Interfaces;
using Valhalla.Infrastructure.Repositories;

namespace Valhalla.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IVikingRepository, InMemoryVikingRepository>();
        return services;
    }
}
