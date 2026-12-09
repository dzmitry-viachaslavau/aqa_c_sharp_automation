using Microsoft.Playwright;
using Toolshop.Framework.Api.Models.Requests;

namespace Toolshop.Framework.Api.Clients;

/// <summary>
/// Client of the /users resource. Returns the raw response: the test decides what is expected,
/// so the same method serves positive and negative tests.
/// </summary>
public class UsersClient(IAPIRequestContext request)
{
    public Task<IAPIResponse> RegisterAsync(UserRequest user) =>
        request.PostAsync("/users/register", new() { Data = Json.Serialize(user) });

    public Task<IAPIResponse> LoginAsync(LoginRequest credentials) =>
        request.PostAsync("/users/login", new() { Data = Json.Serialize(credentials) });

    public Task<IAPIResponse> DeleteAsync(string id, string token) =>
        request.DeleteAsync($"/users/{id}", new()
        {
            Headers = new Dictionary<string, string> { ["Authorization"] = $"Bearer {token}" }
        });
}