using System.Text.Json.Serialization;

namespace Toolshop.Framework.Api.Models.Requests;

/// <summary>
/// Body of POST /users/register. A required field set to null is sent as null (for negative tests);
/// the optional phone is left out when null, because the API answers 422 to an explicit null there.
/// </summary>
public record UserRequest(
    [property: JsonPropertyName("first_name")] string? FirstName,
    [property: JsonPropertyName("last_name")] string? LastName,
    Address Address,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Phone,
    string? Dob,
    string? Password,
    string? Email);