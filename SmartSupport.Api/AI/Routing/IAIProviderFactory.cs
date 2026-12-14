using SmartSupport.Api.AI.Abstractions;
using SmartSupport.Api.AI.Models;

namespace SmartSupport.Api.AI.Routing;

public interface IAIProviderFactory
{
    IAIProvider GetProvider(AIProviderType type);
    bool IsAvailable(AIProviderType type);

    IReadOnlyCollection<AIProviderType> GetAvailableProviders();
}