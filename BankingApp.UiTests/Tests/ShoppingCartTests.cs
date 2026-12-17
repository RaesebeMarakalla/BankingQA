using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace BankingApp.UiTests;

public class ShoppingCartTests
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
    public async Task AddBackpackToCart()
    {
        await page.GotoAsync("https://www.saucedemo.com/");
        var usernameField = page.Locator("#user-name");
        await usernameField.FillAsync("standard_user");
        var passwordField = page.Locator("#password");
        await passwordField.FillAsync("secret_sauce");
        var loginButton = page.Locator("#login-button");
        await loginButton.ClickAsync();

        // Locate and click the "Add to cart" button for the backpack
        var addToCartButton = page.Locator(
    "[data-test='add-to-cart-sauce-labs-backpack']");
        await addToCartButton.ClickAsync();

        // Verify that the cart badge shows "1"
        var cartBadge = page.Locator(".shopping_cart_badge");
        await Expect(cartBadge).ToHaveTextAsync("1");
        var shoppingCart = page.Locator("[data-test='shopping-cart-link']");
        await shoppingCart.ClickAsync();
        await Expect(page).ToHaveURLAsync(
            "https://www.saucedemo.com/cart.html");
        var backpack = page.GetByText("Sauce Labs Backpack");
        await Expect(backpack).ToBeVisibleAsync();
        var removeButton = page.Locator("[data-test='remove-sauce-labs-backpack']");
        await removeButton.ClickAsync();
        await Expect(backpack).ToBeHiddenAsync();

    }

    [Test]
    public async Task RemoveBackpackFromCart()
    {
        await page.GotoAsync("https://www.saucedemo.com/");
        var usernameField = page.Locator("#user-name");
        await usernameField.FillAsync("standard_user");
        var passwordField = page.Locator("#password");
        await passwordField.FillAsync("secret_sauce");
        var loginButton = page.Locator("#login-button");
        await loginButton.ClickAsync();

        // Locate and click the "Add to cart" button for the backpack
        var addToCartButton = page.Locator(
            "[data-test='add-to-cart-sauce-labs-backpack']");
        await addToCartButton.ClickAsync();
        // Verify that the cart badge shows "1"
        var cartBadge = page.Locator(".shopping_cart_badge");   
        await Expect(cartBadge).ToHaveTextAsync("1");

        var shoppingCart = page.Locator("[data-test='shopping-cart-link']");
        await shoppingCart.ClickAsync();
        await Expect(page).ToHaveURLAsync(
            "https://www.saucedemo.com/cart.html");
        var backpack = page.GetByText("Sauce Labs Backpack");
        await Expect(backpack).ToBeVisibleAsync();
        var removeBackpackButton = page.Locator("[data-test='remove-sauce-labs-backpack']");

        Console.WriteLine("Remove button count: " +
            await removeBackpackButton.CountAsync());

        await removeBackpackButton.ClickAsync();
        await Expect(backpack).ToBeHiddenAsync();
        await Expect(page.Locator(".shopping_cart_badge")).ToBeHiddenAsync();
        await page.WaitForTimeoutAsync(1000);
        Console.WriteLine(await page.Locator("body").InnerTextAsync());
        await Expect(backpack).ToBeHiddenAsync();
        await Expect(page.Locator(".shopping_cart_badge")).ToBeHiddenAsync();
      


    }

    [Test]
    public async Task ContinueShopping()
    {
        await page.GotoAsync("https://www.saucedemo.com/");
        var usernameField = page.Locator("#user-name");
        await usernameField.FillAsync("standard_user");
        var passwordField = page.Locator("#password");
        await passwordField.FillAsync("secret_sauce");
        var loginButton = page.Locator("#login-button");
        await loginButton.ClickAsync();
        var addToCartButton = page.Locator(
            "[data-test='add-to-cart-sauce-labs-backpack']");
        await addToCartButton.ClickAsync();
        var shoppingCart = page.Locator("[data-test='shopping-cart-link']");
        await shoppingCart.ClickAsync();
        await Expect(page).ToHaveURLAsync(
            "https://www.saucedemo.com/cart.html");
        var continueShoppingButton = page.Locator("[data-test='continue-shopping']");
        await continueShoppingButton.ClickAsync();  
        var inventoryPage = page.Locator(".inventory_list");
        await Expect(inventoryPage).ToBeVisibleAsync();
        var backpackItem = page.Locator(".inventory_item_name:has-text('Sauce Labs Backpack')");
        await Expect(backpackItem).ToBeVisibleAsync();

    }
}