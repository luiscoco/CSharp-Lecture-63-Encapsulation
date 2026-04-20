namespace EncapsulationDemo09;

public class LibraryBook
{
    public string Title { get; set; }
    public string Author { get; set; }

    // Only the class itself should control availability changes to keep the state consistent.
    public bool IsAvailable { get; private set; } = true;

    public LibraryBook(string title, string author)
    {
        Title = title;
        Author = author;
    }

    public void BorrowBook()
    {
        if (!IsAvailable)
        {
            Console.WriteLine($"Cannot borrow \"{Title}\": the book is already borrowed.");
            return;
        }

        IsAvailable = false;
        Console.WriteLine($"You borrowed \"{Title}\".");
    }

    public void ReturnBook()
    {
        if (IsAvailable)
        {
            Console.WriteLine($"Cannot return \"{Title}\": the book is already available.");
            return;
        }

        IsAvailable = true;
        Console.WriteLine($"You returned \"{Title}\".");
    }

    public void DisplayStatus()
    {
        Console.WriteLine($"Title: {Title}, Author: {Author}, Available: {IsAvailable}");
    }
}

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("Encapsulation Demo 09 - Library Book Availability");
        Console.WriteLine();

        LibraryBook book = new("The Hobbit", "J.R.R. Tolkien");

        book.DisplayStatus();
        book.BorrowBook();
        book.BorrowBook();
        book.DisplayStatus();
        book.ReturnBook();
        book.ReturnBook();
        book.DisplayStatus();
    }
}
