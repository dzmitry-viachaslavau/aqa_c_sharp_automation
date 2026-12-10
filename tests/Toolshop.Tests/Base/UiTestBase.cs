using System.Text.RegularExpressions;
using Allure.Net.Commons;
using Allure.NUnit;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework.Interfaces;
using Toolshop.Framework.Api;
using Toolshop.Framework.Api.Clients;
using Toolshop.Framework.Api.Factories;
using Toolshop.Framework.Api.Models.Requests;
using Toolshop.Framework.Api.Models.Responses;
using Toolshop.Framework.Config;

namespace Toolshop.Tests.Base;

/// <summary>
/// Base class for UI tests. PageTest gives every test a fresh browser context and page.
/// Here: the base URL, `data-test` as the test id attribute, a Playwright trace saved only
/// when the test fails, and test customers created through the API and deleted after the test.
/// </summary>
[AllureNUnit]
[Category("ui")]
public abstract class UiTestBase : PageTest
{
    private readonly List<string> _createdUserIds = [];

    public override BrowserNewContextOptions ContextOptions() => new()
    {
        BaseURL = TestSettings.BaseUrl,
        ViewportSize = new() { Width = 1920, Height = 1080 },
    };

    [SetUp]
    public async Task StartTracing()
    {
        // Toolshop marks elements with data-test="...", Playwright's default is data-testid
        Playwright.Selectors.SetTestIdAttribute("data-test");

        await Context.Tracing.StartAsync(new()
        {
            Title = TestContext.CurrentContext.Test.Name,
            Screenshots = true,
            Snapshots = true,
            Sources = true,
        });
    }

    /// <summary>One TearDown on purpose: NUnit does not guarantee the order of two in one class.</summary>
    [TearDown]
    public async Task StopTracingAndCleanUp()
    {
        await SaveTraceIfFailedAsync();
        await DeleteCreatedUsersAsync();
    }

    /// <summary>Registers a new customer through the API (a precondition, not what the test checks).</summary>
    protected async Task<UserRequest> RegisterCustomerAsync()
    {
        var customer = UserRequestFactory.Valid();
        await using var api = await NewApiContextAsync();
        var response = await new UsersClient(api).RegisterAsync(customer);
        var body = await response.TextAsync();
        Assert.That(response.Status, Is.EqualTo(201), $"Precondition: register a customer. {body}");
        _createdUserIds.Add(Json.Deserialize<UserResponse>(body).Id);
        return customer;
    }

    private Task<IAPIRequestContext> NewApiContextAsync() =>
        Playwright.APIRequest.NewContextAsync(new()
        {
            BaseURL = TestSettings.ApiUrl,
            ExtraHTTPHeaders = new Dictionary<string, string>
            {
                ["Accept"] = "application/json",
                ["Content-Type"] = "application/json",
            },
        });

    private async Task SaveTraceIfFailedAsync()
    {
        if (TestContext.CurrentContext.Result.Outcome.Status != TestStatus.Failed)
        {
            await Context.Tracing.StopAsync();
            return;
        }

        var fileName = Regex.Replace(TestContext.CurrentContext.Test.Name, "[^A-Za-z0-9_-]+", "_");
        var path = Path.Combine(TestContext.CurrentContext.WorkDirectory, "playwright-traces", $"{fileName}.zip");
        // the screenshot first: the page is still open, the trace stops recording below
        AllureApi.AddAttachment("Screenshot on failure", "image/png",
            await Page.ScreenshotAsync(new() { FullPage = true }), ".png");
        await Context.Tracing.StopAsync(new() { Path = path });
        TestContext.AddTestAttachment(path, "Playwright trace");
        // open it at trace.playwright.dev or with `playwright.ps1 show-trace <file>`
        AllureApi.AddAttachment("Playwright trace", "application/zip", path);
    }

    /// <summary>Deletes the customers this test created. Cleanup problems are logged, never thrown.</summary>
    private async Task DeleteCreatedUsersAsync()
    {
        if (_createdUserIds.Count == 0) return;
        try
        {
            await using var api = await NewApiContextAsync();
            var client = new UsersClient(api);
            var login = await client.LoginAsync(new LoginRequest(TestSettings.AdminEmail, TestSettings.AdminPassword));
            var token = Json.Deserialize<LoginResponse>(await login.TextAsync()).AccessToken;
            foreach (var id in _createdUserIds)
            {
                var delete = await client.DeleteAsync(id, token);
                if (delete.Status != 204)
                    TestContext.Progress.WriteLine($"Cleanup: DELETE /users/{id} returned {delete.Status}");
            }
        }
        catch (Exception e)
        {
            TestContext.Progress.WriteLine($"Cleanup: could not delete users: {e.Message}");
        }
        finally
        {
            _createdUserIds.Clear();
        }
    }
}