namespace EncapsulationDemo05;

public class Rectangle
{
    // Encapsulation protects object state by forcing all dimension changes through validation.
    private double _width;
    private double _height;

    public double Width => _width;
    public double Height => _height;
    public double Area => _width * _height;

    public Rectangle(double width, double height)
    {
        if (width <= 0)
        {
            Console.WriteLine($"Invalid starting width: {width}. A default width of 1 will be used.");
            _width = 1;
        }
        else
        {
            _width = width;
        }

        if (height <= 0)
        {
            Console.WriteLine($"Invalid starting height: {height}. A default height of 1 will be used.");
            _height = 1;
        }
        else
        {
            _height = height;
        }
    }

    public void SetWidth(double width)
    {
        if (width <= 0)
        {
            Console.WriteLine($"Width update failed: {width} must be greater than 0.");
            return;
        }

        _width = width;
        Console.WriteLine($"Width updated to {_width}.");
    }

    public void SetHeight(double height)
    {
        if (height <= 0)
        {
            Console.WriteLine($"Height update failed: {height} must be greater than 0.");
            return;
        }

        _height = height;
        Console.WriteLine($"Height updated to {_height}.");
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Width: {Width}, Height: {Height}, Area: {Area}");
        Console.WriteLine();
    }
}

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("Encapsulation Demo 05 - Rectangle");
        Console.WriteLine();

        Rectangle rectangle = new(5, 3);
        rectangle.PrintInfo();

        rectangle.SetWidth(8);
        rectangle.SetHeight(4);
        rectangle.PrintInfo();

        rectangle.SetWidth(0);
        rectangle.SetHeight(-2);
        rectangle.PrintInfo();
    }
}
