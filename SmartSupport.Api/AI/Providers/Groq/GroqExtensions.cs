using Microsoft.Extensions.Options;
using SmartSupport.Api.AI.Abstractions;
using System.Net.Http.Headers;

namespace SmartSupport.Api.AI.Providers.Groq;

public static class GroqExtensions
{
    public static IServiceCollection AddGroqProvider(
        this IServiceCollection services)
    {
        services
            .AddOptions<GroqOptions>()
            .BindConfiguration(GroqOptions.SectionName)
            .ValidateDataAnnotations()
            .Validate(
                options => options.BaseUrl ==
                    "https://api.groq.com/openai/v1/",
                "Invalid Groq base URL.")
            .ValidateOnStart();

        services.AddHttpClient<GroqProvider>(
            (serviceProvider, client) =>
            {
                var options = serviceProvider
                    .GetRequiredService<
                        IOptions<GroqOptions>>()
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
                    .GetRequiredService<GroqProvider>());

        return services;
    }
}