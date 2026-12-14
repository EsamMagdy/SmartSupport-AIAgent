using SmartSupport.Api.AI.Abstractions;
using SmartSupport.Api.AI.Models;

namespace SmartSupport.Api.AI.Routing;

public sealed class AIProviderFactory
    : IAIProviderFactory
{
    private readonly IReadOnlyDictionary<
        AIProviderType, IAIProvider> _providers;

    public AIProviderFactory(
        IEnumerable<IAIProvider> providers)
    {
        _providers = providers.ToDictionary(
            provider => provider.Type);
    }

    public IAIProvider GetProvider(AIProviderType type)
    {
        if (_providers.TryGetValue(
            type,
            out var provider))
        {
            return provider;
        }

        throw new NotSupportedException(
            $"AI provider '{type}' is unavailable.");
    }

    public bool IsAvailable(AIProviderType type)
    {
        return _providers.ContainsKey(type);
    }

    public IReadOnlyCollection<AIProviderType> GetAvailableProviders()
    {
        return _providers.Keys.ToArray();
    }
}