using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModularMonolith.Core;
using ModularMonolith.Core.Marten;

namespace ModularMonolith.Quality.Infrastructure;

public static class ContainerConfig
{
    public static void AddQualityInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddMarten<IQualityDocumentStore>(config, ModularMonolithModule.Integration);
    }
}