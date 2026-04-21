using Marten;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModularMonolith.Core;
using ModularMonolith.Core.Marten;
using ModularMonolith.Integration.Api.Endpoints;
using ModularMonolith.Integration.Application;
using ModularMonolith.Integration.Infrastructure;

namespace ModularMonolith.Integration.Api;

public static class ContainerConfig
{
    public static IServiceCollection AddIntegrationModule(
        this IServiceCollection services,
        IConfiguration config)
    {
        services.AddIntegrationApplication();
        services.AddIntegrationInfrastructure(config);

        return services;
    }

    public static WebApplication MapIntegrationEndpoints(this WebApplication app)
    {
        GetToolByIdEndpoint.Map(app);
        return app;
    }
}
