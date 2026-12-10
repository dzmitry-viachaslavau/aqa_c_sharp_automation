using Microsoft.Playwright;

namespace Toolshop.Framework.Pages;

/// <summary>Login page, /auth/login.</summary>
public class LoginPage(IPage page) : BasePage(page)
{
    public ILocator Email => Page.GetByTestId("email");
    public ILocator Password => Page.GetByTestId("password");
    public ILocator Submit => Page.GetByTestId("login-submit");

    /// <summary>Server-side error shown when the credentials are rejected.</summary>
    public ILocator LoginError => Page.GetByTestId("login-error");
    public ILocator EmailError => Page.GetByTestId("email-error");
    public ILocator PasswordError => Page.GetByTestId("password-error");

    public async Task<LoginPage> OpenAsync()
    {
        await Page.GotoAsync("/auth/login");
        return this;
    }

    /// <summary>Fills the form and clicks Login, without assuming the outcome.</summary>
    public async Task<LoginPage> SubmitCredentialsAsync(string email, string password)
    {
        await Email.FillAsync(email);
        await Password.FillAsync(password);
        await Submit.ClickAsync();
        return this;
    }

    /// <summary>Logs in and expects to land on "My account".</summary>
    public async Task<AccountPage> LoginAsAsync(string email, string password)
    {
        await SubmitCredentialsAsync(email, password);
        await Page.WaitForURLAsync("**/account");
        return new AccountPage(Page);
    }
}