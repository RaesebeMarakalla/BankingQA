using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace BankingApp.UiTests;

public class InventoryTests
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
    public async Task ViewBackpackDetails()
    {
        await page.GotoAsync("https://www.saucedemo.com/");
        var usernameField = page.Locator("#user-name");
        await usernameField.FillAsync("standard_user");
        var passwordField = page.Locator("#password");
        await passwordField.FillAsync("secret_sauce");
        var loginButton = page.Locator("#login-button");
        await loginButton.ClickAsync();
        var backpackItem = page.Locator(".inventory_item_name:has-text('Sauce Labs Backpack')");
        await backpackItem.ClickAsync();
        await Expect(page).ToHaveURLAsync(
            "https://www.saucedemo.com/inventory-item.html?id=4");
        var backpackTitle = page.Locator(".inventory_details_name");
        await Expect(backpackTitle).ToHaveTextAsync("Sauce Labs Backpack");
        var backpackDescription = page.Locator(".inventory_details_desc");
        await Expect(backpackDescription).ToHaveTextAsync(  
            "carry.allTheThings() with the sleek, streamlined Sly Pack that melds uncompromising style with unequaled laptop and tablet protection.");
        var backpackPrice = page.Locator(".inventory_details_price");
        await Expect(backpackPrice).ToHaveTextAsync("$29.99");
    }


    [Test]
    public async Task Inventory_Backpack_IsVisible() 
    {

        await page.GotoAsync("https://www.saucedemo.com/");
        var usernameField = page.Locator("#user-name");
        await usernameField.FillAsync("standard_user");
        var passwordField = page.Locator("#password");
        await passwordField.FillAsync("secret_sauce");
        var loginButton = page.Locator("#login-button");
        await loginButton.ClickAsync();
        var backpackItem = page.Locator(".inventory_item_name:has-text('Sauce Labs Backpack')");
        await Expect(backpackItem).ToBeVisibleAsync();
    }

    [Test]
    public async Task Inventory_MultipleProducts_AreVisible()
    {
        await page.GotoAsync("https://www.saucedemo.com/");
        var usernameField = page.Locator("#user-name");
        await usernameField.FillAsync("standard_user");
        var passwordField = page.Locator("#password");
        await passwordField.FillAsync("secret_sauce");
        var loginButton = page.Locator("#login-button");
        await loginButton.ClickAsync();
        var bikeLight = page.GetByText("Sauce Labs Bike Light");
        await Expect(bikeLight).ToBeVisibleAsync();

        // Locate and verify Bolt T-Shirt
        var boltTShirt = page.Locator(
        "[data-test='inventory-item-name']")
        .Filter(new LocatorFilterOptions
        {
        HasText = "Sauce Labs Bolt T-Shirt"
        });
        await Expect(boltTShirt).ToBeVisibleAsync();

    }

}