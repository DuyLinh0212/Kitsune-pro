using System.Text.Json.Serialization;
using Kitsune.Api.Configuration;
using Kitsune.Api.Endpoints;
using Kitsune.Api.Endpoints.Modules;
using Kitsune.Api.Middleware;
using Kitsune.Application;
using Kitsune.Infrastructure;
using Kitsune.Infrastructure.Security;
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

var jwtSettings = JwtSecuritySettings.ResolveFromConfiguration(
    builder.Configuration,
    builder.Environment.IsDevelopment());

builder.Services.AddKitsuneAuthentication(jwtSettings);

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
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services
    .AddApplicationLayer()
    .AddInfrastructureLayer(builder.Configuration, jwtSettings);

var app = builder.Build();

app.UseExceptionHandler();
app.UseCors("KitsuneDefaultCors");
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapSystemEndpoints();
app.MapAuthEndpoints();
app.MapIdentityEndpoints();
app.MapDictionaryEndpoints();
app.MapLearningEndpoints();
app.MapAssessmentEndpoints();
app.MapCommunityEndpoints();

app.Run();
