using Microsoft.AspNetCore.Mvc;
using SmartSupport.Api.Contracts;
using SmartSupport.Api.Services;

namespace SmartSupport.Api.Controllers;

[ApiController]
[Route("api/chat")]
public sealed class ChatController(IOpenAIService openAIService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ChatResponse>> Send(
        [FromBody] ChatRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await openAIService.SendAsync(
                request.Message,
                cancellationToken);

            return Ok(response);
        }
        catch (HttpRequestException)
        {
            return Problem(
                title: "AI provider request failed.",
                statusCode: StatusCodes.Status502BadGateway);
        }
        catch (InvalidDataException)
        {
            return Problem(
                title: "Invalid AI provider response.",
                statusCode: StatusCodes.Status502BadGateway);
        }
        catch (OperationCanceledException)
            when (!cancellationToken.IsCancellationRequested)
        {
            return Problem(
                title: "AI provider timeout.",
                statusCode: StatusCodes.Status504GatewayTimeout);
        }
    }
}