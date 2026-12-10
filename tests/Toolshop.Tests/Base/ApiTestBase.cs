using Allure.NUnit;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using Toolshop.Framework.Config;

namespace Toolshop.Tests.Base;

/// <summary>
/// Base class for API tests: gives every test its own APIRequestContext with the API base URL
/// and JSON headers (the analogue of the REST Assured SPEC). No browser is started.
/// </summary>
[AllureNUnit]
[Category("api")]
public abstract class ApiTestBase : PlaywrightTest
{
    protected IAPIRequestContext Request = null!;

    [SetUp]
    public async Task CreateApiContext()
    {
        Request = await Playwright.APIRequest.NewContextAsync(new()
        {
            BaseURL = TestSettings.ApiUrl,
            ExtraHTTPHeaders = new Dictionary<string, string>
            {
                ["Accept"] = "application/json",
                ["Content-Type"] = "application/json",
            },
        });
    }

    [TearDown]
    public async Task DisposeApiContext() => await Request.DisposeAsync();
}