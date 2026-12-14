namespace SmartSupport.Api.AI.Models;

public sealed record AIResponse(
    string Answer,
    string Provider,
    string Model,
    // استخدمنا Nullable للـ Token Usage لأن مش كل Provider أو Model بالضرورة بيرجع نفس المعلومات.
    int? InputTokens,
    int? OutputTokens
)
{
    public int? TotalTokens =>
        InputTokens + OutputTokens;
}