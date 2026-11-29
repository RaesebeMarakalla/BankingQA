namespace BankingApp;

public class BankTransferService
{
    public void Transfer(
        BankAccount fromAccount,
        BankAccount toAccount,
        decimal amount)
    {
        fromAccount.Withdraw(amount);

        toAccount.Deposit(amount);
    }


}