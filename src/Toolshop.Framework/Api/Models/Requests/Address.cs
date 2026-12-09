using System.Text.Json.Serialization;

namespace Toolshop.Framework.Api.Models.Requests;

public record Address(
    string Street,
    [property: JsonPropertyName("house_number")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    string? HouseNumber,
    string City,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    string? State,
    string Country,
    [property: JsonPropertyName("postal_code")] string PostalCode);