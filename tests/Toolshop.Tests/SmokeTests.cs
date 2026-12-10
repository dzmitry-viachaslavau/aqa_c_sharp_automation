using System.Text.RegularExpressions;
using Allure.NUnit;
using Microsoft.Playwright.NUnit;
using Toolshop.Framework.Config;

namespace Toolshop.Tests;

[AllureNUnit]
[Parallelizable(ParallelScope.Self)]
public class SmokeTests : PageTest
{
    [Test]
    public async Task HomePageOpens()
    {
        await Page.GotoAsync(TestSettings.BaseUrl);

        await Expect(Page).ToHaveTitleAsync(new Regex("Toolshop"));
    }
}
