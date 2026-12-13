using SmartSupport.Api.Contracts;

namespace SmartSupport.Api.Services;

public interface IOpenAIService
{
    Task<ChatResponse> SendAsync(
        string message,
        CancellationToken cancellationToken);
}