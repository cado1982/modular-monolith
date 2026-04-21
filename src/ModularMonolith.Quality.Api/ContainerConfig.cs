using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModularMonolith.Quality.Application;
using ModularMonolith.Quality.Infrastructure;

namespace ModularMonolith.Quality.Api;

public static class ContainerConfig
{
    public static IServiceCollection AddQualityModule(
        this IServiceCollection services,
        IConfiguration config)
    {
        services.AddQualityApplication();
        services.AddQualityInfrastructure(config);

        return services;
    }
}
