using System.ComponentModel.DataAnnotations;

namespace SmartSupport.Api.Contracts;

public sealed class ChatRequest
{
    [Required]
    [StringLength(4000, MinimumLength = 1)]
    public string Message { get; init; } = string.Empty;
}
