# BankingQA

BankingQA is a .NET 11 test repository containing a small banking
domain library and NUnit test suites for unit, API, and browser-based
quality checks.

## Projects

| Project | Purpose |
| --- | --- |
| `BankingApp` | Bank account deposits, withdrawals, and transfers |
| `BankingApp.Tests` | NUnit unit tests and external REST API tests |
| `BankingApp.UiTests` | Playwright browser tests for Sauce Demo |

The solution is in `BankingQA.slnx`.

### UI test structure

```text
BankingApp.UiTests/
└── Tests/
    ├── CheckoutTests.cs
    ├── InventoryTests.cs
    ├── LoginTests.cs
    └── ShoppingCartTests.cs
```

## Prerequisites

- Windows with .NET SDK 11.0 or later
- PowerShell
- Internet access for the Sauce Demo and JSONPlaceholder tests
- A graphical desktop session for the Playwright tests, which run with
  `Headless = false`

## Restore and build

From the repository root:

```powershell
dotnet restore
dotnet build
```

## Run the tests

Run all test projects:

```powershell
dotnet test .\BankingQA.slnx
```

Run one test project:

```powershell
dotnet test .\BankingApp.Tests\BankingApp.Tests.csproj
dotnet test .\BankingApp.UiTests\BankingApp.UiTests.csproj
```

Run unit tests and exclude the external API category:

```powershell
dotnet test .\BankingApp.Tests\BankingApp.Tests.csproj --filter "Category!=API"
```

Run only API tests:

```powershell
dotnet test .\BankingApp.Tests\BankingApp.Tests.csproj --filter "Category=API"
```

Run one NUnit fixture:

```powershell
dotnet test .\BankingApp.Tests\BankingApp.Tests.csproj --filter "FullyQualifiedName~BankAccountTests"
dotnet test .\BankingApp.UiTests\BankingApp.UiTests.csproj --filter "FullyQualifiedName~LoginTests"
```

## Latest test result

**49 tests passed.**

## Playwright browser setup

Build the UI test project, then install Playwright's Chromium browser:

```powershell
dotnet build .\BankingApp.UiTests\BankingApp.UiTests.csproj
pwsh .\BankingApp.UiTests\bin\Debug\net11.0\playwright.ps1 install chromium
```

The UI suite is currently configured to launch a visible Chromium window.
It covers Sauce Demo login, inventory, shopping cart, and checkout flows.
The sample credentials used by the tests are `standard_user` /
`secret_sauce`.

## Test coverage

The unit test project covers:

- Initial balances and invalid negative balances
- Valid, zero, negative, and boundary deposits and withdrawals
- Insufficient-funds behavior
- Account-to-account transfers
- JSONPlaceholder GET and POST requests

The UI test project covers:

- Successful and unsuccessful login attempts
- Inventory and product details
- Adding and removing cart items
- Continuing shopping
- Successful checkout and checkout validation
- Returning to the inventory after checkout
