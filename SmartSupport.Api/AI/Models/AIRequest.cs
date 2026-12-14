namespace SmartSupport.Api.AI.Models;

public sealed record AIRequest(
    string Message,
    string? Instructions = null,
    int MaxOutputTokens = 1500
);
