using Marten;
using Marten.Events;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ModularMonolith.Core.Marten;

public static class ContainerConfig
{
    public static MartenServiceCollectionExtensions.MartenConfigurationExpression AddMarten<T>(
        this IServiceCollection services,
        IConfiguration config,
        ModularMonolithModule module) where T : class, IDocumentStore
    {
        var connectionString = config.GetConnectionString("modularmonolith")
                               ?? throw new InvalidOperationException(
                                   "Connection string 'modularmonolith' not found. Ensure the Aspire Postgres resource is referenced.");

        services.AddMartenStore<T>(options =>
        {
            options.Connection(connectionString);
            options.DatabaseSchemaName = module.ToString().ToLowerInvariant();
        });
        
        return services.AddMarten(options =>
        {
            options.Connection(connectionString);
            options.DatabaseSchemaName = module.ToString().ToLowerInvariant();
            options.Events.StreamIdentity = StreamIdentity.AsGuid;
        })
        .ApplyAllDatabaseChangesOnStartup();
    }
}