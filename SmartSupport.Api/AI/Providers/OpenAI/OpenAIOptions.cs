using System.ComponentModel.DataAnnotations;

namespace SmartSupport.Api.AI.Providers.OpenAI;

public sealed class OpenAIOptions
{
    public const string SectionName = "AI:OpenAI";

    public bool Enabled { get; init; }

    [Required]
    public string ApiKey { get; init; } = string.Empty;

    [Required]
    [Url]
    public string BaseUrl { get; init; } =
        "https://api.openai.com/v1/";

    [Required]
    public string Model { get; init; } = string.Empty;

    [Range(5, 300)]
    public int TimeoutSeconds { get; init; } = 90;
}