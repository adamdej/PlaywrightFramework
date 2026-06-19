using Allure.NUnit;
using Allure.NUnit.Attributes;
using NUnit.Framework;
using PlaywrightCSharpFramework.Core;
using PlaywrightCSharpFramework.Pages;
using System.Text.RegularExpressions;
using static Microsoft.Playwright.Assertions;
//using PlaywrightCSharpFramework.Utilities;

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

    [Test]
    [AllureFeature("Authentication")]
    [AllureStory("Invalid Username")]
    public async Task InvalidUsername()
    {
        var loginPage = new LoginPage(Page);
        var errorElement = Page.Locator("[data-test='error']");
        var inventoryPage = new InventoryPage(Page);

        await loginPage.OpenAsync(Settings.BaseUrl);

        await loginPage.LoginAsync(
            TestDataManager.Data.InvalidUser.Username,
            TestDataManager.Data.ValidUser.Password);

        Assert.That(
            await inventoryPage.IsLoadedAsync(),
            Is.False);

        Assert.That(
            await errorElement.TextContentAsync(),
<<<<<<< HEAD
            Is.EqualTo("Epic sadface: Username and password do not match any user in this servic"));
=======
            Is.EqualTo(TestDataManager.Data.ErrorMessages.InvalidCredentials));
>>>>>>> feature/tests

    }

    [Test]
    [AllureFeature("Authentication")]
    [AllureStory("Invalid Password")]
    public async Task InvalidPassword()
    {
        //Log.Information("Starting Invalid Password Test");
        var loginPage = new LoginPage(Page);
        var errorElement = Page.Locator("[data-test='error']");
        var inventoryPage = new InventoryPage(Page);

        await loginPage.OpenAsync(Settings.BaseUrl);

        await loginPage.LoginAsync(
            TestDataManager.Data.ValidUser.Username,
            TestDataManager.Data.InvalidUser.Password);

        Assert.That(
            await inventoryPage.IsLoadedAsync(),
            Is.False);

        Assert.That(
            await errorElement.TextContentAsync(),
            Is.EqualTo(TestDataManager.Data.ErrorMessages.InvalidCredentials));
       
        //Log.Information("Invalid Password Test Passed");
    }

    [Test]
    [AllureFeature("Authentication")]
    [AllureStory("Locked out User")]
    public async Task LockedOutUser()
    {
        var loginPage = new LoginPage(Page);
        var errorElement = Page.Locator("[data-test='error']");
        var inventoryPage = new InventoryPage(Page);

        await loginPage.OpenAsync(Settings.BaseUrl);

        await loginPage.LoginAsync(
            TestDataManager.Data.LockedOutUser.Username,
            TestDataManager.Data.LockedOutUser.Password);

        Assert.That(
            await inventoryPage.IsLoadedAsync(),
            Is.False);

        Assert.That(
            await errorElement.TextContentAsync(),
            Is.EqualTo(TestDataManager.Data.ErrorMessages.LockedOut));
    }

    [Test]
    [AllureFeature("Authentication")]
    [AllureStory("Empty Username")]

    public async Task EmptyUsername()
    {
        var loginPage = new LoginPage(Page);
        var errorElement = Page.Locator("[data-test='error']");
        var inventoryPage = new InventoryPage(Page);
        await loginPage.OpenAsync(Settings.BaseUrl);
        await loginPage.LoginAsync(
            "",
            TestDataManager.Data.ValidUser.Password);
        Assert.That(
            await inventoryPage.IsLoadedAsync(),
            Is.False);
        Assert.That(
            await errorElement.TextContentAsync(),
            Is.EqualTo(TestDataManager.Data.ErrorMessages.EmptyUsername));
    }

    [Test]
    [AllureFeature("Authentication")]
    [AllureStory("Empty Password")]
    public async Task EmptyPassword()
    {
        var loginPage = new LoginPage(Page);
        var errorElement = Page.Locator("[data-test='error']");
        var inventoryPage = new InventoryPage(Page);
        await loginPage.OpenAsync(Settings.BaseUrl);
        await loginPage.LoginAsync(
            TestDataManager.Data.ValidUser.Username,
            "");
        Assert.That(
            await inventoryPage.IsLoadedAsync(),
            Is.False);
        Assert.That(
            await errorElement.TextContentAsync(),
            Is.EqualTo(TestDataManager.Data.ErrorMessages.EmptyPassword));
    }

}