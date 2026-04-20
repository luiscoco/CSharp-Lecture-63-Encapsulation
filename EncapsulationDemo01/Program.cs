namespace EncapsulationDemo01;

public class BankAccount
{
    // Encapsulation: the balance is private, so only this class can change it.
    private decimal _balance;

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine($"Deposit failed: {amount:C} is not a valid deposit amount.");
            return;
        }

        _balance += amount;
        Console.WriteLine($"Deposit successful: {amount:C} added. New balance: {_balance:C}");
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine($"Withdrawal failed: {amount:C} is not a valid withdrawal amount.");
            return;
        }

        if (amount > _balance)
        {
            Console.WriteLine($"Withdrawal failed: insufficient funds. Current balance: {_balance:C}");
            return;
        }

        _balance -= amount;
        Console.WriteLine($"Withdrawal successful: {amount:C} removed. New balance: {_balance:C}");
    }

    public decimal GetBalance()
    {
        return _balance;
    }
}

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("Encapsulation Demo 01 - Bank Account");
        Console.WriteLine();

        BankAccount account = new();

        account.Deposit(500m);
        account.Deposit(-50m);
        account.Withdraw(125m);
        account.Withdraw(1000m);
        account.Withdraw(-10m);

        Console.WriteLine();
        Console.WriteLine($"Final balance: {account.GetBalance():C}");
    }
}
