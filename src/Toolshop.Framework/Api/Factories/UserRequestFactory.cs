using Toolshop.Framework.Api.Models.Requests;

namespace Toolshop.Framework.Api.Factories;

/// <summary>
/// Creates valid UserRequests for POST /users/register: random name and date of birth,
/// unique email and password, so each test owns its data and tests can run in parallel.
/// Negative tests take Valid() and change one field with `with { ... }`.
/// </summary>
public static class UserRequestFactory
{
    private static readonly string[] FirstNames = ["John", "Anna", "Michael", "Olga", "David", "Maria", "Peter", "Elena"];
    private static readonly string[] LastNames = ["Smith", "Ivanov", "Miller", "Petrova", "Brown", "Novak", "Wagner", "Kowalski"];

    /// <summary>The API accepts customers 18..75 years old; stay well inside the range.</summary>
    private const int MinAgeYears = 20;
    private const int MaxAgeYears = 70;

    public static UserRequest Valid() => new(
        FirstName: Pick(FirstNames),
        LastName: Pick(LastNames),
        Address: new Address("Main street", "12", "Vienna", "Vienna", "AT", "1010"),
        Phone: "0987654321",
        Dob: RandomDob(),
        Password: RandomPassword(),
        Email: RandomEmail());

    /// <summary>Without the optional fields: phone, house number and state are not sent at all.</summary>
    public static UserRequest ValidWithoutOptionalFields() => Valid() with
    {
        Phone = null,
        Address = new Address("Main street", null, "Vienna", null, "AT", "1010"),
    };

    /// <summary>Date of birth as yyyy-MM-dd, making the customer 20 to 70 years old.</summary>
    public static string RandomDob() =>
        DateTime.Today
            .AddYears(-Random.Shared.Next(MinAgeYears, MaxAgeYears + 1))
            .AddDays(-Random.Shared.Next(365))
            .ToString("yyyy-MM-dd");

    /// <summary>Unique on every call: the API answers 409 to a duplicate email.</summary>
    public static string RandomEmail() => $"user-{Guid.NewGuid()}@example.com";

    /// <summary>At least 8 characters, upper and lower case, a digit and a symbol.</summary>
    public static string RandomPassword() => $"Aa1!{Guid.NewGuid()}";

    private static string Pick(string[] values) => values[Random.Shared.Next(values.Length)];
}