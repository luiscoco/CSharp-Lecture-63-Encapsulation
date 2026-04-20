namespace EncapsulationDemo12;

public class BadBankAccount
{
    // Public fields allow any code to assign unrealistic or invalid values.
    public string OwnerName = string.Empty;
    public decimal Balance;
}

public class BankAccount
{
    public string OwnerName { get; }

    // Encapsulation hides balance changes behind methods that enforce the rules.
    private decimal _balance;

    public BankAccount(string ownerName)
    {
        OwnerName = ownerName;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine($"Deposit failed: {amount:C} is not valid.");
            return;
        }

        _balance += amount;
        Console.WriteLine($"Deposit successful. Balance is now {_balance:C}");
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine($"Withdrawal failed: {amount:C} is not valid.");
            return;
        }

        if (amount > _balance)
        {
            Console.WriteLine($"Withdrawal failed: cannot withdraw {amount:C} from {_balance:C}");
            return;
        }

        _balance -= amount;
        Console.WriteLine($"Withdrawal successful. Balance is now {_balance:C}");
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
        Console.WriteLine("Encapsulation Demo 12 - Bad Design vs Encapsulated Design");
        Console.WriteLine();

        Console.WriteLine("Part 1: Bad design");
        BadBankAccount badAccount = new();
        badAccount.OwnerName = "Chris";
        badAccount.Balance = -500m;
        Console.WriteLine($"Owner: {badAccount.OwnerName}, Balance: {badAccount.Balance:C}");
        Console.WriteLine("The balance is invalid, but public fields allowed it.");
        Console.WriteLine();

        Console.WriteLine("Part 2: Encapsulated design");
        BankAccount goodAccount = new("Chris");
        goodAccount.Deposit(500m);
        goodAccount.Deposit(-100m);
        goodAccount.Withdraw(100m);
        goodAccount.Withdraw(1000m);
        Console.WriteLine($"Final protected balance: {goodAccount.GetBalance():C}");
        Console.WriteLine();

        Console.WriteLine("Comparison:");
        Console.WriteLine("Bad design allows any code to create invalid account data.");
        Console.WriteLine("Encapsulation protects the balance by validating every change.");
    }
}
