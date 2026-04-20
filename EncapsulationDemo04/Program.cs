namespace EncapsulationDemo04;

public class Student
{
    // Keeping the grade list private prevents code outside the class from adding invalid values directly.
    private readonly List<int> _grades = [];

    public string Name { get; }

    public Student(string name)
    {
        Name = name;
    }

    public void AddGrade(int grade)
    {
        if (grade < 0 || grade > 100)
        {
            Console.WriteLine($"Grade rejected: {grade} is not between 0 and 100.");
            return;
        }

        _grades.Add(grade);
        Console.WriteLine($"Grade {grade} added.");
    }

    public double GetAverage()
    {
        if (_grades.Count == 0)
        {
            return 0;
        }

        return _grades.Average();
    }

    public void PrintGrades()
    {
        Console.WriteLine($"Student: {Name}");
        Console.WriteLine(_grades.Count == 0
            ? "Grades: No grades recorded."
            : $"Grades: {string.Join(", ", _grades)}");
    }
}

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("Encapsulation Demo 04 - Student Grade Manager");
        Console.WriteLine();

        Student student = new("Marco");

        student.AddGrade(90);
        student.AddGrade(75);
        student.AddGrade(105);
        student.AddGrade(-4);
        student.AddGrade(88);

        Console.WriteLine();
        student.PrintGrades();
        Console.WriteLine($"Average: {student.GetAverage():F2}");
    }
}
