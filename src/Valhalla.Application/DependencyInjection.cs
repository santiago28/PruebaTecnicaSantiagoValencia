using Microsoft.Extensions.DependencyInjection;
using Valhalla.Application.UseCases.Vikings;

namespace Valhalla.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<GetAllVikingsUseCase>();
        services.AddScoped<GetVikingByIdUseCase>();
        services.AddScoped<CreateVikingUseCase>();
        services.AddScoped<UpdateVikingUseCase>();
        services.AddScoped<DeleteVikingUseCase>();

        return services;
    }
}
