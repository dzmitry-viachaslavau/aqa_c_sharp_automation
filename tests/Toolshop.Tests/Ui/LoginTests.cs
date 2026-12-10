using System.Text.RegularExpressions;
using Toolshop.Framework.Pages;
using Toolshop.Tests.Base;

namespace Toolshop.Tests.Ui;

[Parallelizable(ParallelScope.Self)]
public class LoginTests : UiTestBase
{
    [Test]
    [Description("A customer logs in, lands on 'My account', signs out and sees 'Sign in' again")]
    public async Task CustomerCanLoginAndLogout()
    {
        var customer = await RegisterCustomerAsync();

        var loginPage = await new LoginPage(Page).OpenAsync();
        var accountPage = await loginPage.LoginAsAsync(customer.Email!, customer.Password!);

        await Expect(accountPage.Title).ToHaveTextAsync("My account");
        await Expect(Page).ToHaveURLAsync(new Regex("/account$"));

        var afterLogout = await accountPage.Header.SignOutAsync();

        await Expect(Page).ToHaveURLAsync(new Regex("/auth/login$"));
        await Expect(afterLogout.Header.SignInLink).ToBeVisibleAsync();
    }

    [Test]
    [Description("A wrong password for an existing account is rejected and no session is created")]
    public async Task WrongPasswordIsRejected()
    {
        var customer = await RegisterCustomerAsync();

        var loginPage = await new LoginPage(Page).OpenAsync();
        await loginPage.SubmitCredentialsAsync(customer.Email!, "Wrong-password-123!");

        await ExpectLoginRejectedAsync(loginPage);
    }

    [Test]
    [Description("An email without an account is rejected and no session is created")]
    public async Task UnknownEmailIsRejected()
    {
        var loginPage = await new LoginPage(Page).OpenAsync();
        await loginPage.SubmitCredentialsAsync($"nobody-{Guid.NewGuid()}@example.com", "Whatever-123!");

        await ExpectLoginRejectedAsync(loginPage);
    }

    [TestCase("", "any-password", "Email is required", null, TestName = "Login validation: empty email")]
    [TestCase("user@example.com", "", null, "Password is required", TestName = "Login validation: empty password")]
    [TestCase("", "", "Email is required", "Password is required", TestName = "Login validation: both fields empty")]
    [TestCase("not-an-email", "any-password", "Email format is invalid", null, TestName = "Login validation: malformed email")]
    [Description("Invalid form input shows a message under each invalid field and none under a valid one")]
    public async Task InvalidFormInputShowsValidationMessages(
        string email, string password, string? expectedEmailError, string? expectedPasswordError)
    {
        var loginPage = await new LoginPage(Page).OpenAsync();
        await loginPage.SubmitCredentialsAsync(email, password);

        // Present messages first: they wait for the form to render, so the "is hidden" checks are meaningful
        if (expectedEmailError is not null)
            await Expect(loginPage.EmailError).ToHaveTextAsync(expectedEmailError);
        if (expectedPasswordError is not null)
            await Expect(loginPage.PasswordError).ToHaveTextAsync(expectedPasswordError);
        if (expectedEmailError is null)
            await Expect(loginPage.EmailError).ToBeHiddenAsync();
        if (expectedPasswordError is null)
            await Expect(loginPage.PasswordError).ToBeHiddenAsync();
        await Expect(Page).ToHaveURLAsync(new Regex("/auth/login$"));
    }

    private async Task ExpectLoginRejectedAsync(LoginPage loginPage)
    {
        await Expect(loginPage.LoginError).ToHaveTextAsync("Invalid email or password");
        await Expect(Page).ToHaveURLAsync(new Regex("/auth/login$"));
        await Expect(loginPage.Header.SignInLink).ToBeVisibleAsync();
    }
}