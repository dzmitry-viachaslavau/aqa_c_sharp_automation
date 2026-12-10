using Microsoft.Playwright;

namespace Toolshop.Framework.Pages.Components;

/// <summary>Top navigation bar, the same on every page.</summary>
public class Header(IPage page)
{
    /// <summary>"Sign in" link; shown only to a logged-out user.</summary>
    public ILocator SignInLink => page.GetByTestId("nav-sign-in");

    /// <summary>User menu with the customer's name; shown only to a logged-in user.</summary>
    public ILocator UserMenu => page.GetByTestId("nav-menu");

    public async Task<LoginPage> SignOutAsync()
    {
        await UserMenu.ClickAsync();
        await page.GetByTestId("nav-sign-out").ClickAsync();
        return new LoginPage(page);
    }
}