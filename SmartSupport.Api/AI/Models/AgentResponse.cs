namespace SmartSupport.Api.AI.Models;

public sealed record AgentResponse(string Answer, string Provider, string Model,
    int Turns, int ToolCalls, int? InputTokens, int? OutputTokens)
{
    public int? TotalTokens => InputTokens + OutputTokens;
}
