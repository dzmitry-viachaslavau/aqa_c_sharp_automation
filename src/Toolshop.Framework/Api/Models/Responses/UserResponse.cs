using System.Text.Json.Serialization;
using Toolshop.Framework.Api.Models.Requests;

namespace Toolshop.Framework.Api.Models.Responses;

/// <summary>Body of a user returned by POST /users/register and GET /users/{id}.</summary>
public record UserResponse(
    string Id,
    [property: JsonPropertyName("first_name")] string FirstName,
    [property: JsonPropertyName("last_name")] string LastName,
    Address Address,
    string? Phone,
    string Dob,
    string Email,
    [property: JsonPropertyName("created_at")] string CreatedAt);