namespace EncapsulationDemo10;

public class ShoppingCart
{
    // Returning the raw list would let outside code bypass validation and change the cart directly.
    private readonly List<string> _items = [];

    public int ItemCount => _items.Count;

    public void AddItem(string item)
    {
        if (string.IsNullOrWhiteSpace(item))
        {
            Console.WriteLine("Add item failed: item name cannot be empty.");
            return;
        }

        _items.Add(item);
        Console.WriteLine($"Added: {item}");
    }

    public void RemoveItem(string item)
    {
        if (string.IsNullOrWhiteSpace(item))
        {
            Console.WriteLine("Remove item failed: item name cannot be empty.");
            return;
        }

        if (_items.Remove(item))
        {
            Console.WriteLine($"Removed: {item}");
        }
        else
        {
            Console.WriteLine($"Item not found: {item}");
        }
    }

    public void DisplayItems()
    {
        Console.WriteLine(_items.Count == 0
            ? "Cart is empty."
            : $"Cart items: {string.Join(", ", _items)}");
        Console.WriteLine($"Item count: {ItemCount}");
        Console.WriteLine();
    }
}

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("Encapsulation Demo 10 - Shopping Cart");
        Console.WriteLine();

        ShoppingCart cart = new();

        cart.AddItem("Milk");
        cart.AddItem("Bread");
        cart.AddItem("");
        cart.DisplayItems();

        cart.RemoveItem("Bread");
        cart.RemoveItem("Eggs");
        cart.RemoveItem(" ");
        cart.DisplayItems();
    }
}
