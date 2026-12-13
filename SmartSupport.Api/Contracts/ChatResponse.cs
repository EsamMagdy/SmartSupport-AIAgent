namespace SmartSupport.Api.Contracts;

public sealed record ChatResponse(
    string Answer,
    string Model,
    int InputTokens,
    int OutputTokens,
    int TotalTokens
);