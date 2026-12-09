using System.Text.Json;

namespace Toolshop.Framework.Api;

/// <summary>One place for JSON settings, shared by all API clients and tests.</summary>
public static class Json
{
    /// <summary>
    /// Web defaults: camelCase names for properties without [JsonPropertyName] (City -> city)
    /// and case-insensitive reading.
    /// </summary>
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public static string Serialize<T>(T value) => JsonSerializer.Serialize(value, Options);

    public static T Deserialize<T>(string json) =>
        JsonSerializer.Deserialize<T>(json, Options)
        ?? throw new InvalidOperationException($"Response body is not a {typeof(T).Name}: {json}");
}