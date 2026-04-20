namespace EncapsulationDemo06;

public class Car
{
    // Encapsulation prevents impossible or unsafe values like negative speed or 500 km/h.
    private int _currentSpeed;

    public void Accelerate(int amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Acceleration failed: amount must be greater than 0.");
            return;
        }

        _currentSpeed += amount;

        if (_currentSpeed > 200)
        {
            _currentSpeed = 200;
        }

        Console.WriteLine($"Car accelerated by {amount}. Current speed: {_currentSpeed}");
    }

    public void Brake(int amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Brake failed: amount must be greater than 0.");
            return;
        }

        _currentSpeed -= amount;

        if (_currentSpeed < 0)
        {
            _currentSpeed = 0;
        }

        Console.WriteLine($"Car slowed down by {amount}. Current speed: {_currentSpeed}");
    }

    public int GetCurrentSpeed()
    {
        return _currentSpeed;
    }
}

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("Encapsulation Demo 06 - Car Speed Control");
        Console.WriteLine();

        Car car = new();

        car.Accelerate(50);
        car.Accelerate(180);
        car.Accelerate(-10);
        car.Brake(30);
        car.Brake(500);
        car.Brake(-5);

        Console.WriteLine();
        Console.WriteLine($"Final speed: {car.GetCurrentSpeed()}");
    }
}
