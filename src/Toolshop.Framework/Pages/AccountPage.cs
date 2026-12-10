using Microsoft.Playwright;

namespace Toolshop.Framework.Pages;

/// <summary>"My account" page, /account, where a customer lands after login.</summary>
public class AccountPage(IPage page) : BasePage(page)
{
    public ILocator Title => Page.GetByTestId("page-title");
}