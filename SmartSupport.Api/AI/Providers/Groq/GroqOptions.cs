using System.ComponentModel.DataAnnotations;

namespace SmartSupport.Api.AI.Providers.Groq;

public sealed class GroqOptions
{
    public const string SectionName = "AI:Groq";

    public bool Enabled { get; init; }

    [Required]
    public string ApiKey { get; init; } = string.Empty;

    [Required]
    [Url]
    public string BaseUrl { get; init; } =
        "https://api.groq.com/openai/v1/";

    [Required]
    public string Model { get; init; } = string.Empty;

    [Range(5, 300)]
    public int TimeoutSeconds { get; init; } = 90;
}
