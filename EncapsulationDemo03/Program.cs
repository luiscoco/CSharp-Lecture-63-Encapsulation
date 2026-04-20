namespace EncapsulationDemo03;

public class Product
{
    public string Name { get; set; }
    public decimal Price { get; set; }

    // The private setter allows outside code to read stock, but only this class can change it.
    public int Stock { get; private set; }

    public Product(string name, decimal price, int stock)
    {
        Name = name;
        Price = price;
        Stock = stock < 0 ? 0 : stock;
    }

    public void AddStock(int amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Add stock failed: amount must be greater than 0.");
            PrintStatus();
            return;
        }

        Stock += amount;
        Console.WriteLine($"{amount} units added to stock.");
        PrintStatus();
    }

    public void Sell(int amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Sale failed: amount must be greater than 0.");
            PrintStatus();
            return;
        }

        if (amount > Stock)
        {
            Console.WriteLine("Sale failed: not enough stock available.");
            PrintStatus();
            return;
        }

        Stock -= amount;
        Console.WriteLine($"{amount} units sold.");
        PrintStatus();
    }

    public void PrintStatus()
    {
        Console.WriteLine($"Product: {Name}, Price: {Price:C}, Stock: {Stock}");
        Console.WriteLine();
    }
}

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("Encapsulation Demo 03 - Product Stock Control");
        Console.WriteLine();

        Product product = new("Notebook", 4.99m, 10);
        product.PrintStatus();

        product.AddStock(5);
        product.AddStock(-2);
        product.Sell(8);
        product.Sell(20);
        product.Sell(-1);
    }
}
