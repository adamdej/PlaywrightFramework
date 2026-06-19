using Allure.NUnit;
using Allure.NUnit.Attributes;
using NUnit.Framework;
using PlaywrightCSharpFramework.Core;
using PlaywrightCSharpFramework.Pages;
using System.Text.RegularExpressions;
using static Microsoft.Playwright.Assertions;

namespace PlaywrightCSharpFramework.Tests;

[AllureNUnit]
[AllureSuite("SauceDemo")]
public class LoginTests : BaseTest
{
    [Test]
    [AllureFeature("Authentication")]
    [AllureStory("Valid login")]
    public async Task ValidUserCanLogin()
    {
        var loginPage = new LoginPage(Page);
        var inventoryPage = new InventoryPage(Page);

        await loginPage.OpenAsync(Settings.BaseUrl);

        await loginPage.LoginAsync(
            Settings.Username,
            Settings.Password);

        await Expect(Page)
            .ToHaveURLAsync(new Regex("inventory.html"));

        Assert.That(
            await inventoryPage.IsLoadedAsync(),
            Is.True);

        Assert.That(
            await inventoryPage.ProductCountAsync(),
            Is.GreaterThan(0));
    }
}