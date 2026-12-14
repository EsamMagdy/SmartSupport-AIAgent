using SmartSupport.Api.AI.Abstractions;
using SmartSupport.Api.AI.Models;

namespace SmartSupport.Api.AI.Providers.Anthropic;

public sealed class AnthropicProvider : IAIProvider
{
    public AIProviderType Type => AIProviderType.Anthropic;

    public Task<AIResponse> SendAsync(
        AIRequest request,
        CancellationToken cancellationToken = default)
    {
        // Call Anthropic API
        throw new NotImplementedException();
    }
}