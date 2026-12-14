using SmartSupport.Api.AI.Models;

namespace SmartSupport.Api.AI.Abstractions;

public interface IAIProvider
{
    AIProviderType Type { get; }

    Task<AIResponse> SendAsync(
        AIRequest request,
        CancellationToken cancellationToken = default);
}
