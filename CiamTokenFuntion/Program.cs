using App.CiamAuthentication.Interfaces;
using App.CiamAuthentication.SignatureProviders;
using CiamTokenFunctionApp.Services.JWT;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Azure.Functions.Worker.Extensions.OpenApi;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = FunctionsApplication.CreateBuilder(args);

// Determine environment (from AZURE_FUNCTIONS_ENVIRONMENT)
var envName = builder.Environment.EnvironmentName; // e.g., Development, SIT, UAT, Production

// Configuration
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{envName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

// Services (DI)
builder.Services.AddSingleton(builder.Configuration);

// Optional: OpenAPI (if using)
builder.Services.AddSingleton<IOpenApiHttpTriggerContext, OpenApiHttpTriggerContext>();

//ciamToken Service
builder.Services.AddScoped<ISigner, AzureKeyVaultHsmSigner>();
builder.Services.AddSingleton<IAuthenitcate, AuthenticateService>();
builder.Services.AddMemoryCache();
// Build and run
var app = builder.Build();
app.Run();