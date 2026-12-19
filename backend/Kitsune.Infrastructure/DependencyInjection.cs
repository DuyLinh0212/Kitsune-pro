using Kitsune.Application.Common.Interfaces;
using Kitsune.Application.Modules.Assessment;
using Kitsune.Application.Modules.Community;
using Kitsune.Application.Modules.Dictionary;
using Kitsune.Application.Modules.Identity;
using Kitsune.Application.Modules.Learning;
using Kitsune.Application.Modules.System;
using Kitsune.Infrastructure.Modules.Assessment;
using Kitsune.Infrastructure.Modules.Community;
using Kitsune.Infrastructure.Modules.Dictionary;
using Kitsune.Infrastructure.Modules.Identity;
using Kitsune.Infrastructure.Modules.Learning;
using Kitsune.Infrastructure.Persistence;
using Kitsune.Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kitsune.Infrastructure;

public static class InfrastructureDependencyInjection
{
    public static IServiceCollection AddInfrastructureLayer(
        this IServiceCollection services,
        IConfiguration configuration,
        JwtSecuritySettings jwtSettings)
    {
        var rawConnection = Environment.GetEnvironmentVariable("DATABASE_URL")
            ?? configuration.GetConnectionString("DefaultConnection")
            ?? string.Empty;

        var normalized = PostgresConnectionStringResolver.NormalizeConnectionString(rawConnection);
        var environment = configuration["ASPNETCORE_ENVIRONMENT"] ?? "Development";

        services.AddSingleton(jwtSettings);
        services.AddSingleton<IPasswordHashService, PasswordHashService>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

        services.AddSingleton<IDatabaseConnectionFactory>(_ =>
            new NpgsqlConnectionFactory(normalized, environment));
        services.AddScoped<ISystemHealthService, PostgresSystemHealthService>();
        services.AddScoped<ISystemAnalyticsRepository, SystemAnalyticsRepository>();

        services.AddScoped<IIdentityReadRepository, IdentityReadRepository>();
        services.AddScoped<IIdentityWriteRepository, IdentityWriteRepository>();

        services.AddScoped<IDictionaryReadRepository, DictionaryReadRepository>();
        services.AddScoped<IDictionaryWriteRepository, DictionaryWriteRepository>();
        services.AddScoped<IVocabularyFolderRepository, VocabularyFolderRepository>();

        services.AddScoped<ILearningReadRepository, LearningReadRepository>();
        services.AddScoped<ILearningWriteRepository, LearningWriteRepository>();
        services.AddScoped<ISrsRepository, SrsRepository>();

        services.AddScoped<IAssessmentReadRepository, AssessmentReadRepository>();
        services.AddScoped<IAssessmentWriteRepository, AssessmentWriteRepository>();

        services.AddScoped<ICommunityReadRepository, CommunityReadRepository>();
        services.AddScoped<ICommunityWriteRepository, CommunityWriteRepository>();

        return services;
    }
}
