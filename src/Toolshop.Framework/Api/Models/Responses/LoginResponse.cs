using System.Text.Json.Serialization;

namespace Toolshop.Framework.Api.Models.Responses;

/// <summary>Body of POST /users/login: the JWT used as a Bearer token.</summary>
public record LoginResponse([property: JsonPropertyName("access_token")] string AccessToken);