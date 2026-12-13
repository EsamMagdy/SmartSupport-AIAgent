using System.ComponentModel.DataAnnotations;

namespace SmartSupport.Api.Options;

public sealed class OpenAIOptions
{
    public const string SectionName = "OpenAI";

    [Required]
    public string ApiKey { get; init; } = string.Empty;

    [Required]
    [Url]
    public string BaseUrl { get; init; } = string.Empty;

    [Required]
    public string Model { get; init; } = string.Empty;

    [Range(1, 10000)]
    public int MaxOutputTokens { get; init; } = 1500;

    [Range(5, 300)]
    public int TimeoutSeconds { get; init; } = 90;
}
