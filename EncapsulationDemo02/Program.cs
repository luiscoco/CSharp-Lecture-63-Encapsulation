namespace EncapsulationDemo02;

public class Person
{
    public string Name { get; set; }

    // Encapsulation: age is stored internally so invalid values cannot be assigned directly.
    private int _age;
    public int Age => _age;

    public Person(string name)
    {
        Name = name;
    }

    public void SetAge(int age)
    {
        if (age < 0 || age > 120)
        {
            Console.WriteLine($"Age update failed: {age} is outside the valid range of 0 to 120.");
            return;
        }

        _age = age;
        Console.WriteLine($"Age updated successfully to {_age}.");
    }

    public void DisplayInfo()
    {
        // Hiding direct field access improves safety because every age update must pass validation first.
        Console.WriteLine($"Name: {Name}, Age: {Age}");
    }
}

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("Encapsulation Demo 02 - Person Age Validation");
        Console.WriteLine();

        Person person = new("Alicia");

        person.DisplayInfo();
        person.SetAge(28);
        person.DisplayInfo();
        person.SetAge(-5);
        person.SetAge(150);
        person.DisplayInfo();
    }
}
