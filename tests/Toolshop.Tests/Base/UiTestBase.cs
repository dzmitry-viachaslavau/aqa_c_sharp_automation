using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework.Interfaces;
using Toolshop.Framework.Config;

namespace Toolshop.Tests.Base;

/// <summary>
/// Base class for UI tests. PageTest gives every test a fresh browser context and page.
/// Here: the base URL, `data-test` as the test id attribute, and a Playwright trace
/// that is saved only when the test fails.
/// </summary>
[Category("ui")]
public abstract class UiTestBase : PageTest
{
    /// <summary>Settings of the browser context PageTest creates: relative URLs work in GotoAsync.</summary>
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

    [TearDown]
    public async Task StopTracing()
    {
        var failed = TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed;
        if (!failed)
        {
            await Context.Tracing.StopAsync();
            return;
        }

        var fileName = string.Join("_", TestContext.CurrentContext.Test.Name.Split(Path.GetInvalidFileNameChars()));
        var path = Path.Combine(TestContext.CurrentContext.WorkDirectory, "playwright-traces", $"{fileName}.zip");
        await Context.Tracing.StopAsync(new() { Path = path });
        TestContext.AddTestAttachment(path, "Playwright trace");
    }
}