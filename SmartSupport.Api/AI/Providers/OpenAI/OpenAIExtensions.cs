using Microsoft.Extensions.Options;
using SmartSupport.Api.AI.Abstractions;
using System.Net.Http.Headers;

namespace SmartSupport.Api.AI.Providers.OpenAI;

public static class OpenAIExtensions
{
    public static IServiceCollection AddOpenAIProvider(
        this IServiceCollection services)
    {
        services
            .AddOptions<OpenAIOptions>()
            .BindConfiguration(OpenAIOptions.SectionName)
            .ValidateDataAnnotations()
            .Validate(
                options => options.BaseUrl ==
                    "https://api.openai.com/v1/",
                "Invalid OpenAI base URL.")
            .ValidateOnStart();

        services.AddHttpClient<OpenAIProvider>(
            (serviceProvider, client) =>
            {
                var options = serviceProvider
                    .GetRequiredService<
                        IOptions<OpenAIOptions>>()
                    .Value;

                client.BaseAddress =
                    new Uri(options.BaseUrl);

                client.Timeout =
                    TimeSpan.FromSeconds(
                        options.TimeoutSeconds);

                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        options.ApiKey);
            });

        services.AddTransient<IAIProvider>(
            serviceProvider =>
                serviceProvider
                    .GetRequiredService<OpenAIProvider>());

        return services;
    }
}
