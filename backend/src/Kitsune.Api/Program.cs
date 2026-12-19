using System.Text.Json.Serialization;
using Kitsune.Api.Configuration;
using Kitsune.Api.Endpoints;
using Kitsune.Api.Middleware;
using Kitsune.Modules.Assessment.Infrastructure;
using Kitsune.Modules.Assessment.Presentation;
using Kitsune.Modules.Community.Infrastructure;
using Kitsune.Modules.Community.Presentation;
using Kitsune.Modules.Dictionary.Infrastructure;
using Kitsune.Modules.Dictionary.Presentation;
using Kitsune.Modules.Identity.Infrastructure;
using Kitsune.Modules.Identity.Presentation;
using Kitsune.Modules.Learning.Infrastructure;
using Kitsune.Modules.Learning.Presentation;
using Kitsune.Shared.Infrastructure;
using Scalar.AspNetCore;

DotEnvLoader.LoadNearestEnvFiles();

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

var allowedOrigins = (Environment.GetEnvironmentVariable("ALLOWED_ORIGINS")
        ?? builder.Configuration["Cors:AllowedOrigins"]
        ?? "http://localhost:5173,http://localhost:5174")
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

builder.Services.AddCors(options =>
{
    options.AddPolicy("KitsuneDefaultCors", policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services
    .AddSharedInfrastructure(builder.Configuration)
    .AddIdentityModule()
    .AddDictionaryModule()
    .AddLearningModule()
    .AddAssessmentModule()
    .AddCommunityModule();

var app = builder.Build();

app.UseExceptionHandler();
app.UseCors("KitsuneDefaultCors");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapSystemEndpoints();
app.MapIdentityEndpoints();
app.MapDictionaryEndpoints();
app.MapLearningEndpoints();
app.MapAssessmentEndpoints();
app.MapCommunityEndpoints();

app.Run();
