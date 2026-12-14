using Microsoft.Extensions.Options;
using SmartSupport.Api.AI.Abstractions;
using SmartSupport.Api.AI.Models;
using System.Text.Json;

namespace SmartSupport.Api.AI.Providers.Groq;

public sealed class GroqProvider : IAIProvider
{
    private readonly HttpClient _httpClient;

    private readonly GroqOptions _options;

    private readonly ILogger<GroqProvider> _logger;

    public AIProviderType Type => AIProviderType.Groq;

    public GroqProvider(
        HttpClient httpClient,
        IOptions<GroqOptions> options,
        ILogger<GroqProvider> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<AIResponse> SendAsync(
        AIRequest request,
        CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            model = _options.Model,

            messages = new[]
            {
                new
                {
                    role = "system",

                    content = request.Instructions ??
                        "You are a helpful customer support assistant."
                },

                new
                {
                    role = "user",
                    content = request.Message
                }
            },

            max_completion_tokens =
                request.MaxOutputTokens
        };

        using var response =
            await _httpClient.PostAsJsonAsync(
                "chat/completions",
                payload,
                cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning(
                "Groq request failed. StatusCode: {StatusCode}",
                (int)response.StatusCode);

            response.EnsureSuccessStatusCode();
        }

        await using var stream =
            await response.Content.ReadAsStreamAsync(
                cancellationToken);

        using var document =
            await JsonDocument.ParseAsync(
                stream,
                cancellationToken: cancellationToken);

        var root = document.RootElement;

        var choices = root.GetProperty("choices");

        if (choices.GetArrayLength() == 0)
        {
            throw new InvalidDataException(
                "Groq returned no choices.");
        }

        var choice = choices[0];

        var finishReason = choice
            .GetProperty("finish_reason")
            .GetString();

        if (finishReason != "stop")
        {
            throw new InvalidDataException(
                $"Groq response ended with: {finishReason}");
        }

        var answer = choice
            .GetProperty("message")
            .GetProperty("content")
            .GetString();

        if (string.IsNullOrWhiteSpace(answer))
        {
            throw new InvalidDataException(
                "Groq returned no usable text.");
        }

        int? inputTokens = null;

        int? outputTokens = null;

        if (root.TryGetProperty("usage", out var usage))
        {
            if (usage.TryGetProperty(
                "prompt_tokens",
                out var input))
            {
                inputTokens = input.GetInt32();
            }

            if (usage.TryGetProperty(
                "completion_tokens",
                out var output))
            {
                outputTokens = output.GetInt32();
            }
        }

        return new AIResponse(
            Answer: answer,

            Provider: Type.ToString(),

            Model: root.GetProperty("model").GetString()
                ?? _options.Model,

            InputTokens: inputTokens,

            OutputTokens: outputTokens);
    }
}