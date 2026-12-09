using System.Text.Json;
using Toolshop.Framework.Api;
using Toolshop.Framework.Api.Clients;
using Toolshop.Framework.Api.Factories;
using Toolshop.Framework.Api.Models.Requests;
using Toolshop.Framework.Api.Models.Responses;
using Toolshop.Framework.Config;
using Toolshop.Tests.Base;

namespace Toolshop.Tests.Api.Users;

[Parallelizable(ParallelScope.Self)]
public class RegisterUserTests : ApiTestBase
{
    /// <summary>Id of the user the current test created, for the cleanup.</summary>
    private string? _createdUserId;

    private static IEnumerable<TestCaseData> InvalidRegistrations()
    {
        var valid = UserRequestFactory.Valid();
        var today = DateTime.Today;
        yield return Case("first_name is null", valid with { FirstName = null }, "first_name");
        yield return Case("first_name is empty", valid with { FirstName = "" }, "first_name");
        yield return Case("last_name is null", valid with { LastName = null }, "last_name");
        yield return Case("email is null", valid with { Email = null }, "email");
        yield return Case("email is empty", valid with { Email = "" }, "email");
        yield return Case("password is null", valid with { Password = null }, "password");
        yield return Case("password is empty", valid with { Password = "" }, "password");
        yield return Case("password is shorter than 8 characters", valid with { Password = "Aa1!" }, "password");
        yield return Case("password has no digit", valid with { Password = "Strong!Pass" }, "password");
        yield return Case("password has no symbol", valid with { Password = "Str0ngPass1" }, "password");
        yield return Case("password has no upper case letter", valid with { Password = "str0ng!pass1" }, "password");
        yield return Case("dob is null", valid with { Dob = null }, "dob");
        yield return Case("customer is younger than 18", valid with { Dob = today.AddYears(-10).ToString("yyyy-MM-dd") }, "dob");
        yield return Case("customer is older than 75", valid with { Dob = today.AddYears(-100).ToString("yyyy-MM-dd") }, "dob");
    }

    private static TestCaseData Case(string name, UserRequest request, string errorField) =>
        new TestCaseData(request, errorField).SetName($"Register returns 422: {name}");

    /// <summary>Deletes the user the test created. Cleanup problems are logged, never thrown.</summary>
    [TearDown]
    public async Task DeleteCreatedUser()
    {
        if (_createdUserId is null) return;
        try
        {
            var client = new UsersClient(Request);
            var login = await client.LoginAsync(new LoginRequest(TestSettings.AdminEmail, TestSettings.AdminPassword));
            var token = Json.Deserialize<LoginResponse>(await login.TextAsync()).AccessToken;
            var delete = await client.DeleteAsync(_createdUserId, token);
            if (delete.Status != 204)
                TestContext.Progress.WriteLine($"Cleanup: DELETE /users/{_createdUserId} returned {delete.Status}");
        }
        catch (Exception e)
        {
            TestContext.Progress.WriteLine($"Cleanup: could not delete user {_createdUserId}: {e.Message}");
        }
        finally
        {
            _createdUserId = null;
        }
    }

    [Test]
    [Description("POST /users/register returns 201 and the created user, without the password")]
    public async Task RegisterNewUser()
    {
        var request = UserRequestFactory.Valid();

        var response = await new UsersClient(Request).RegisterAsync(request);

        var body = await response.TextAsync();
        Assert.That(response.Status, Is.EqualTo(201), body);
        var user = Json.Deserialize<UserResponse>(body);
        _createdUserId = user.Id;
        using (Assert.EnterMultipleScope())
        {
            Assert.That(user.FirstName, Is.EqualTo(request.FirstName));
            Assert.That(user.LastName, Is.EqualTo(request.LastName));
            Assert.That(user.Phone, Is.EqualTo(request.Phone));
            Assert.That(user.Dob, Is.EqualTo(request.Dob));
            Assert.That(user.Email, Is.EqualTo(request.Email));
            Assert.That(user.Address, Is.EqualTo(request.Address));
            Assert.That(user.Id, Is.Not.Empty);
            Assert.That(user.CreatedAt, Is.Not.Empty);
            Assert.That(JsonDocument.Parse(body).RootElement.TryGetProperty("password", out _), Is.False,
                "response must not contain the password");
        }
    }

    [TestCaseSource(nameof(InvalidRegistrations))]
    [Description("POST /users/register returns 422 and names only the invalid field")]
    public async Task RegisterWithInvalidDataReturns422(UserRequest request, string errorField)
    {
        var response = await new UsersClient(Request).RegisterAsync(request);

        var body = await response.TextAsync();
        Assert.That(response.Status, Is.EqualTo(422), body);
        var errors = Json.Deserialize<Dictionary<string, string[]>>(body);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(errors.Keys, Is.EquivalentTo(new[] { errorField }));
            Assert.That(errors[errorField], Is.Not.Empty);
        }
    }

    [Test]
    [Description("POST /users/register returns 409 for an email that is already taken")]
    public async Task RegisterDuplicateEmailReturns409()
    {
        var client = new UsersClient(Request);
        var first = UserRequestFactory.Valid();
        var firstResponse = await client.RegisterAsync(first);
        var firstBody = await firstResponse.TextAsync();
        Assert.That(firstResponse.Status, Is.EqualTo(201), firstBody);
        _createdUserId = Json.Deserialize<UserResponse>(firstBody).Id;

        var response = await client.RegisterAsync(UserRequestFactory.Valid() with { Email = first.Email });

        Assert.That(response.Status, Is.EqualTo(409));
        var errors = Json.Deserialize<Dictionary<string, string[]>>(await response.TextAsync());
        Assert.That(errors["email"][0], Does.Contain("already exists"));
    }
}