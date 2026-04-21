using Microsoft.Extensions.DependencyInjection;
using ModularMonolith.Integration.Application.Services;
using ModularMonolith.Integration.Contracts.Services;

namespace ModularMonolith.Integration.Application;

public static class ContainerConfig
{
    public static void AddIntegrationApplication(this IServiceCollection services)
    {
        services.AddScoped<IToolService, ToolService>();
    }
}