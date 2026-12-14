using Microsoft.AspNetCore.Mvc;
using SmartSupport.Api.AI.Models;
using SmartSupport.Api.AI.Routing;
using SmartSupport.Api.Contracts;

namespace SmartSupport.Api.Controllers;

[ApiController]
[Route("api/chat")]
public sealed class ChatController : ControllerBase
{
    private readonly IAIProviderFactory _factory;

    public ChatController(IAIProviderFactory factory)
    {
        _factory = factory;
    }

    [HttpPost("{provider}")]
    public async Task<IActionResult> Chat(
        AIProviderType provider,
        [FromBody] ChatRequest request,
        CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(provider))
        {
            return BadRequest("Invalid AI provider.");
        }

        var aiProvider = _factory.GetProvider(provider);

        var response = await aiProvider.SendAsync(
            new AIRequest(request.Message),
            cancellationToken);

        return Ok(response);
    }

    [HttpGet("providers")]
    public IActionResult GetProviders()
    {
        var providers = _factory
            .GetAvailableProviders()
            .Select(provider => provider.ToString());

        return Ok(providers);
    }
}