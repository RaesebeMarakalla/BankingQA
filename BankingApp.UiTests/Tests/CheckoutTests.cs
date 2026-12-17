using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace BankingApp.UiTests;


public class CheckoutTests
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
    public async Task CompleteCheckout()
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
        var checkoutButton = page.Locator("[data-test='checkout']");
        await checkoutButton.ClickAsync();
        var firstNameField = page.Locator("[data-test='firstName']");
        await firstNameField.FillAsync("John");
        var lastNameField = page.Locator("[data-test='lastName']");
        await lastNameField.FillAsync("Doe");   
        var postalCodeField = page.Locator("[data-test='postalCode']");
        await postalCodeField.FillAsync("12345");
        var continueButton = page.Locator("[data-test='continue']");    
        await continueButton.ClickAsync();
        var checkoutItem = page.Locator(".inventory_item_name");
        await Expect(checkoutItem).ToHaveTextAsync("Sauce Labs Backpack");
        var finishButton = page.Locator("[data-test='finish']");
        await finishButton.ClickAsync();
        var confirmationMessage = page.Locator(".complete-header");
        await Expect(confirmationMessage).ToHaveTextAsync("Thank you for your order!");
    }

    [Test]
    public async Task CheckoutWithMissingPostalCode()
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
        var checkoutButton = page.Locator("[data-test='checkout']");
        await checkoutButton.ClickAsync();
        var firstNameField = page.Locator("[data-test='firstName']");
        await firstNameField.FillAsync("John");
        var lastNameField = page.Locator("[data-test='lastName']");
        await lastNameField.FillAsync("Doe");   
        // Note: Postal code field is intentionally left empty
        var continueButton = page.Locator("[data-test='continue']");    
        await continueButton.ClickAsync();
        var errorMessage = page.Locator("[data-test='error']");
        await Expect(errorMessage).ToBeVisibleAsync();
        await Expect(errorMessage).ToHaveTextAsync(
            "Error: Postal Code is required");
    }

    [Test]
    public async Task CheckoutWithMissingFirstName()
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
        var checkoutButton = page.Locator("[data-test='checkout']");
        await checkoutButton.ClickAsync();      
        var lastNameField = page.Locator("[data-test='lastName']");
        await lastNameField.FillAsync(""); 
        var firstNameField = page.Locator("[data-test='firstName']");
        await firstNameField.FillAsync(""); 
        var postalCodeField = page.Locator("[data-test='postalCode']");
        await postalCodeField.FillAsync("Doe"); 
        var continueButton = page.Locator("[data-test='continue']");    
        await continueButton.ClickAsync();
        var errorMessage = page.Locator("[data-test='error']");
        await Expect(errorMessage).ToBeVisibleAsync();
        await Expect(errorMessage).ToHaveTextAsync(
            "Error: First Name is required");

    }

    [Test]
    public async Task CheckoutWithMissingLastName()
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
        var checkoutButton = page.Locator("[data-test='checkout']");
        await checkoutButton.ClickAsync();
        var firstNameField = page.Locator("[data-test='firstName']");
        await firstNameField.FillAsync("John");
        var lastNameField = page.Locator("[data-test='lastName']");
        await lastNameField.FillAsync("");
        var postalCodeField = page.Locator("[data-test='postalCode']");
        await postalCodeField.FillAsync("12345");
        var continueButton = page.Locator("[data-test='continue']");
        await continueButton.ClickAsync();
        var errorMessage = page.Locator("[data-test='error']");
        await Expect(errorMessage).ToBeVisibleAsync();
        await Expect(errorMessage).ToHaveTextAsync(
            "Error: Last Name is required");
            

    }
    [Test]
    public async Task BackHomeAfterCheckout()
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
        var checkoutButton = page.Locator("[data-test='checkout']");
        await checkoutButton.ClickAsync();
        var firstNameField = page.Locator("[data-test='firstName']");
        await firstNameField.FillAsync("John");
        var lastNameField = page.Locator("[data-test='lastName']");
        await lastNameField.FillAsync("Doe");
        var postalCodeField = page.Locator("[data-test='postalCode']");
        await postalCodeField.FillAsync("12345");
        var continueButton = page.Locator("[data-test='continue']");
        await continueButton.ClickAsync();
        var finishButton = page.Locator("[data-test='finish']");
        await finishButton.ClickAsync();
        var backHomeButton = page.Locator("[data-test='back-to-products']");
        await backHomeButton.ClickAsync();
        await Expect(page).ToHaveURLAsync(
            "https://www.saucedemo.com/inventory.html");

    }

}