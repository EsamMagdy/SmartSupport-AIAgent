using System.Text.Json;

namespace SmartSupport.Api.AI.Models;

public sealed record ToolDefinition(string Name, string Description, JsonElement Parameters);