using SmartSupport.Api.AI.Abstractions;
using SmartSupport.Api.AI.Providers.Anthropic;
using SmartSupport.Api.AI.Providers.Groq;
using SmartSupport.Api.AI.Providers.OpenAI;
using SmartSupport.Api.AI.Routing;

namespace SmartSupport.Api.AI;

public static class DependencyInjection
{
    public static IServiceCollection AddAIProviders(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        if (configuration.GetValue<bool>(
            "AI:Groq:Enabled"))
        {
            services.AddGroqProvider();
        }

        if (configuration.GetValue<bool>(
            "AI:OpenAI:Enabled"))
        {
            services.AddOpenAIProvider();
        }

        if (configuration.GetValue<bool>(
            "AI:Anthropic:Enabled"))
        {
            throw new NotSupportedException(
                "Anthropic provider is not implemented yet.");
        }

        services.AddScoped<
            IAIProviderFactory,
            AIProviderFactory>();

        return services;
    }
}