using Microsoft.Playwright;

namespace PlaywrightCSharpFramework.Pages;

public sealed class LoginPage
{
    private readonly IPage _page;

    public LoginPage(IPage page)
    {
        _page = page;
    }

    public async Task OpenAsync(string url)
    {
        await _page.GotoAsync(url);
    }

    public async Task LoginAsync(string username, string password)
    {
        await _page.GetByPlaceholder("Username")
            .FillAsync(username);

        await _page.GetByPlaceholder("Password")
            .FillAsync(password);

        await _page.GetByRole(AriaRole.Button,
                new() { Name = "Login" })
            .ClickAsync();
    }
}