using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace BankingApp.UiTests;

public class LoginTests
{
    private IPlaywright playwright = null!;
    private IBrowser browser = null!;
    private IPage page = null!;

    [SetUp]
    public async Task Setup()
    {
        playwright = await Playwright.CreateAsync();

        browser = await playwright.Chromium.LaunchAsync(
            new BrowserTypeLaunchOptions
            {
                Headless = false
            });

        page = await browser.NewPageAsync();
    }

    [TearDown]
    public async Task TearDown()
    {
        await browser.CloseAsync();
        playwright.Dispose();
    }

    [Test]
    public async Task OpenSauceDemo()
    {
        await page.GotoAsync("https://www.saucedemo.com/");

        Assert.That(await page.TitleAsync(),
            Is.EqualTo("Swag Labs"));
        var usernameField = page.Locator("#user-name");
        await usernameField.FillAsync("standard_user");

        var passwordField = page.Locator("#password");
        await passwordField.FillAsync("secret_sauce");
        var loginButton = page.Locator("#login-button");
        await loginButton.ClickAsync();
        await Expect(page).ToHaveURLAsync(
        "https://www.saucedemo.com/inventory.html");
    }
    [Test]
    public async Task LoginWithIncorrectPassword()
    {
        await page.GotoAsync("https://www.saucedemo.com/");
        var usernameField = page.Locator("#user-name");
        await usernameField.FillAsync("standard_user");

        var passwordField = page.Locator("#password");
        await passwordField.FillAsync("wrong_password");
        var loginButton = page.Locator("#login-button");
        await loginButton.ClickAsync();
        var errorMessage = page.Locator("[data-test='error']");
        await Expect(errorMessage).ToBeVisibleAsync();
        await Expect(errorMessage).ToHaveTextAsync(
            "Epic sadface: Username and password do not match any user in this service");

    }

    [Test]
    public async Task LoginWithIncorrectUsername()
    {
        await page.GotoAsync("https://www.saucedemo.com/");
        var usernameField = page.Locator("#user-name");
        await usernameField.FillAsync("wrong_user");
        var passwordField = page.Locator("#password");
        await passwordField.FillAsync("secret_sauce");
        var loginButton = page.Locator("#login-button");
        await loginButton.ClickAsync();
        var errorMessage = page.Locator("[data-test='error']");
        await Expect(errorMessage).ToBeVisibleAsync();
        await Expect(errorMessage).ToHaveTextAsync(
            "Epic sadface: Username and password do not match any user in this service");

    }

    [Test]
    public async Task LoginWithEmptyUsername()
    {
        await page.GotoAsync("https://www.saucedemo.com/");
        var usernameField = page.Locator("#user-name");
        await usernameField.FillAsync("");
        var passwordField = page.Locator("#password");
        await passwordField.FillAsync("secret_sauce");
        var loginButton = page.Locator("#login-button");
        await loginButton.ClickAsync();
        var errorMessage = page.Locator("[data-test='error']");
        await Expect(errorMessage).ToBeVisibleAsync();
        await Expect(errorMessage).ToHaveTextAsync(
            "Epic sadface: Username is required");

    }

    [Test]
    public async Task LoginWithEmptyPassword()
    {
        await page.GotoAsync("https://www.saucedemo.com/");
        var usernameField = page.Locator("#user-name");
        await usernameField.FillAsync("standard_user");
        var passwordField = page.Locator("#password");
        await passwordField.FillAsync("");
        var loginButton = page.Locator("#login-button");
        await loginButton.ClickAsync();
        var errorMessage = page.Locator("[data-test='error']");
        await Expect(errorMessage).ToBeVisibleAsync();
        await Expect(errorMessage).ToHaveTextAsync(
            "Epic sadface: Password is required");

    }

    [Test]
    public async Task LoginWithEmptyCredentials()
    {
        await page.GotoAsync("https://www.saucedemo.com/");
        var usernameField = page.Locator("#user-name");
        await usernameField.FillAsync("");
        var passwordField = page.Locator("#password");
        await passwordField.FillAsync("");
        var loginButton = page.Locator("#login-button");
        await loginButton.ClickAsync();
        var errorMessage = page.Locator("[data-test='error']");
        await Expect(errorMessage).ToBeVisibleAsync();
        await Expect(errorMessage).ToHaveTextAsync(
            "Epic sadface: Username is required");
    }
}