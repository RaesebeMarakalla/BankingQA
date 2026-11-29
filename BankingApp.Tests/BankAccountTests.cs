using System;
using System.Collections.Generic;
using NUnit.Framework;
using BankingApp;

namespace BankingApp.Tests;

[TestFixture]
public class BankAccountTests
{
    private BankAccount _account = null!;

    [SetUp]
    public void SetUp()
    {
        _account = new BankAccount(1000m);
    }

    [Test]
    public void Deposit_ValidAmount_IncreasesBalance()
    {
        // Act
        _account.Deposit(200m);

        // Assert
        Assert.That(_account.Balance, Is.EqualTo(1200m));
    }

    [Test]
    public void Deposit_ZeroAmount_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => _account.Deposit(0m));
    }

    [Test]
    public void Deposit_NegativeAmount_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => _account.Deposit(-100m));
    }

    [Test]
    public void CreateAccount_NegativeBalance_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => new BankAccount(-500m));
    }

    [Test]
    public void Withdraw_ValidAmount_DecreasesBalance()
    {
        _account.Withdraw(300m);

        Assert.That(_account.Balance, Is.EqualTo(700m));
    }

    [Test]
    public void Withdraw_ExactBalance_SetsBalanceToZero()
    {
        _account.Withdraw(1000m);

        Assert.That(_account.Balance, Is.EqualTo(0m));
    }

    [Test]
    public void Withdraw_InsufficientFunds_ThrowsException()
    {
        Assert.Throws<InvalidOperationException>(
            () => _account.Withdraw(1500m));
    }

    [Test]
    public void Withdraw_ZeroAmount_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => _account.Withdraw(0m));
    }

    [Test]
    public void Withdraw_NegativeAmount_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => _account.Withdraw(-200m));
    }

    [TestCase(500, 100, 600)]
    [TestCase(500, 200, 700)]
    [TestCase(500, 500, 1000)]
    [TestCase(500, 1000, 1500)]
    public void Deposit_ShouldReturnCorrectBalance(
        decimal initialBalance,
        decimal depositAmount,
        decimal expectedBalance)
    {
        // Arrange
        BankAccount account = new BankAccount(initialBalance);

        // Act
        account.Deposit(depositAmount);

        // Assert
        Assert.That(account.Balance, Is.EqualTo(expectedBalance));
    }

    private static IEnumerable<TestCaseData> BoundaryWithdrawalCases()
    {
        yield return new TestCaseData(1000m, 999.99m, 0.01m);
        yield return new TestCaseData(1000m, 1000m, 0m);
    }

    [TestCase(1000, 100, 900)]
    [TestCase(1000, 300, 700)]
    [TestCase(1000, 500, 500)]
    [TestCase(1000, 1000, 0)]
    [TestCaseSource(nameof(BoundaryWithdrawalCases))]
    public void Withdraw_ShouldReturnCorrectBalance(
        decimal initialBalance,
        decimal withdrawalAmount,
        decimal expectedBalance)
    {
        // Arrange
        BankAccount account = new BankAccount(initialBalance);

        // Act
        account.Withdraw(withdrawalAmount);

        // Assert
        Assert.That(account.Balance, Is.EqualTo(expectedBalance));
    }

    [TestCase(0)]
    [TestCase(-100)]
    [TestCase(-500)]
    public void Withdraw_InvalidAmount_ThrowsException(decimal amount)
    {
        Assert.Throws<ArgumentException>(
            () => _account.Withdraw(amount));
    }
}