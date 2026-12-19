using Kitsune.Application.Modules.Assessment;
using Kitsune.Application.Modules.Community;
using Kitsune.Application.Modules.Dictionary;
using Kitsune.Application.Modules.Identity;
using Kitsune.Application.Modules.Learning;
using Microsoft.Extensions.DependencyInjection;

namespace Kitsune.Application;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplicationLayer(this IServiceCollection services)
    {
        services.AddScoped<SearchUsersByFilterHandler>();
        services.AddScoped<GetAllRolesHandler>();
        services.AddScoped<SearchVocabulariesByFilterHandler>();
        services.AddScoped<SearchKanjiByFilterHandler>();
        services.AddScoped<SearchGrammarPointsByFilterHandler>();
        services.AddScoped<SearchLearningTopicsByFilterHandler>();
        services.AddScoped<SearchExamsByFilterHandler>();
        services.AddScoped<SearchQuizzesByFilterHandler>();
        services.AddScoped<SearchCommunityPostsByFilterHandler>();

        return services;
    }
}
