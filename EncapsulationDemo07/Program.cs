namespace EncapsulationDemo07;

public class Employee
{
    public string Name { get; set; }
    public string Role { get; set; }

    // Salary is private because sensitive data should not be changed or exposed freely.
    private decimal _salary;

    public Employee(string name, string role, decimal salary)
    {
        Name = name;
        Role = role;
        _salary = salary;
    }

    public void IncreaseSalary(decimal percentage)
    {
        if (percentage < 0)
        {
            Console.WriteLine("Salary update failed: percentage cannot be negative.");
            return;
        }

        decimal increaseAmount = _salary * (percentage / 100m);
        _salary += increaseAmount;
        Console.WriteLine($"Salary increased by {percentage}%.");
    }

    public void DisplayPublicInfo()
    {
        Console.WriteLine($"Employee: {Name}, Role: {Role}");
        Console.WriteLine("Salary is private and not shown in public information.");
    }

    public void DisplayFullInfo()
    {
        Console.WriteLine($"Employee: {Name}, Role: {Role}, Salary: {_salary:C}");
    }
}

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("Encapsulation Demo 07 - Employee Salary Privacy");
        Console.WriteLine();

        Employee employee = new("Nina", "Team Lead", 52000m);

        employee.DisplayPublicInfo();
        Console.WriteLine();

        employee.DisplayFullInfo();
        employee.IncreaseSalary(10);
        employee.DisplayFullInfo();
        employee.IncreaseSalary(-5);
        employee.DisplayFullInfo();
    }
}
