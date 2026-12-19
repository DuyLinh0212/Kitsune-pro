using Kitsune.Application.Common.Interfaces;
using Kitsune.Application.Modules.Assessment;
using Kitsune.Application.Modules.Community;
using Kitsune.Application.Modules.Dictionary;
using Kitsune.Application.Modules.Identity;
using Kitsune.Application.Modules.Learning;
using Kitsune.Infrastructure.Modules.Assessment;
using Kitsune.Infrastructure.Modules.Community;
using Kitsune.Infrastructure.Modules.Dictionary;
using Kitsune.Infrastructure.Modules.Identity;
using Kitsune.Infrastructure.Modules.Learning;
using Kitsune.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kitsune.Infrastructure;

public static class InfrastructureDependencyInjection
{
    public static IServiceCollection AddInfrastructureLayer(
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

        services.AddScoped<IIdentityReadRepository, IdentityReadRepository>();
        services.AddScoped<IDictionaryReadRepository, DictionaryReadRepository>();
        services.AddScoped<ILearningReadRepository, LearningReadRepository>();
        services.AddScoped<IAssessmentReadRepository, AssessmentReadRepository>();
        services.AddScoped<ICommunityReadRepository, CommunityReadRepository>();

        return services;
    }
}
