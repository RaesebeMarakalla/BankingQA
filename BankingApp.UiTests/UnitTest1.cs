namespace BankingApp.UiTests;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

public class Tests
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
}
