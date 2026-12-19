using Kitsune.Shared.Application.Abstractions;
using Kitsune.Shared.Infrastructure.Health;
using Kitsune.Shared.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kitsune.Shared.Infrastructure;

public static class SharedInfrastructureDependencyInjection
{
    public static IServiceCollection AddSharedInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var rawConnection = Environment.GetEnvironmentVariable("DATABASE_URL")
            ?? configuration.GetConnectionString("DefaultConnection")
            ?? string.Empty;

        var normalized = PostgresConnectionStringResolver.NormalizeConnectionString(rawConnection);
        var environment = configuration["ASPNETCORE_ENVIRONMENT"] ?? "Development";

        services.AddSingleton<IDatabaseConnectionFactory>(_ =>
            new NpgsqlConnectionFactory(normalized, environment));
        services.AddScoped<ISystemHealthService, PostgresSystemHealthService>();

        return services;
    }
}
