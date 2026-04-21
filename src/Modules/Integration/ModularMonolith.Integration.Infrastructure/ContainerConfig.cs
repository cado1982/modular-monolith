using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModularMonolith.Core;
using ModularMonolith.Core.Marten;
using ModularMonolith.Integration.Domain.Interfaces;

namespace ModularMonolith.Integration.Infrastructure;

public static class ContainerConfig
{
    public static void AddIntegrationInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddMarten<IIntegrationDocumentStore>(config, ModularMonolithModule.Integration);
    }
}