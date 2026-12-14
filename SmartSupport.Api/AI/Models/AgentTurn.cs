namespace SmartSupport.Api.AI.Models;

public sealed record AgentTurn(string? Answer, IReadOnlyList<ToolCall> Calls,
    int? InputTokens, int? OutputTokens, string Model);
