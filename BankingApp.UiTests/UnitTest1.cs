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


}
