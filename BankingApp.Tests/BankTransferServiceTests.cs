using NUnit.Framework;
using BankingApp;

namespace BankingApp.Tests;

[TestFixture]
public class BankTransferServiceTests
{
    [Test]
    public void Transfer_ValidAmount_UpdatesBothAccountBalances()
    {
        // Arrange
        BankAccount fromAccount = new BankAccount(1000m);
        BankAccount toAccount = new BankAccount(500m);

        BankTransferService transferService = new BankTransferService();

        // Act
        transferService.Transfer(fromAccount, toAccount, 200m);

        // Assert
        Assert.That(fromAccount.Balance, Is.EqualTo(800m));
        Assert.That(toAccount.Balance, Is.EqualTo(700m));
    }
    [Test]
    public void Transfer_InsufficientFunds_DoesNotChangeBalances()
    {
        // Arrange
        BankAccount fromAccount = new BankAccount(100m);
        BankAccount toAccount = new BankAccount(500m);

        BankTransferService transferService = new BankTransferService();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            transferService.Transfer(fromAccount, toAccount, 200m));

        // Assert
        Assert.That(fromAccount.Balance, Is.EqualTo(100m));
        Assert.That(toAccount.Balance, Is.EqualTo(500m));
    }

    [Test]
    public void Transfer_NegativeAmount_ThrowsException()
    {
        // Arrange
        BankAccount fromAccount = new BankAccount(1000m);
        BankAccount toAccount = new BankAccount(500m);

        BankTransferService transferService = new BankTransferService();

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            transferService.Transfer(fromAccount, toAccount, -100m));

        Assert.That(fromAccount.Balance, Is.EqualTo(1000m));
        Assert.That(toAccount.Balance, Is.EqualTo(500m));
    }

    [Test]
    public void Transfer_ZeroAmount_ThrowsException()
    {
        // Arrange
        BankAccount fromAccount = new BankAccount(1000m);
        BankAccount toAccount = new BankAccount(500m);

        BankTransferService transferService = new BankTransferService();

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            transferService.Transfer(fromAccount, toAccount, 0m));

        Assert.That(fromAccount.Balance, Is.EqualTo(1000m));
        Assert.That(toAccount.Balance, Is.EqualTo(500m));
    }
}