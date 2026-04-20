# Lecture 63: Encapsulation Practice Projects

This folder contains 12 small C# console applications that demonstrate encapsulation in different ways.
Each project focuses on one idea:

- keeping data private
- validating values before changing object state
- exposing safe public methods instead of raw fields
- protecting collections and sensitive data
- comparing bad design with encapsulated design

All projects are beginner-friendly and use one `Program.cs` file so the logic is easy to read.

## How to run a project

From this folder, run any project with:

```powershell
dotnet run --project .\EncapsulationDemo01
```

Change the folder name to run a different demo:

- `EncapsulationDemo01`
- `EncapsulationDemo02`
- `EncapsulationDemo03`
- `EncapsulationDemo04`
- `EncapsulationDemo05`
- `EncapsulationDemo06`
- `EncapsulationDemo07`
- `EncapsulationDemo08`
- `EncapsulationDemo09`
- `EncapsulationDemo10`
- `EncapsulationDemo11`
- `EncapsulationDemo12`

## Project Guide

### EncapsulationDemo01 - Bank account with private balance

This project shows the most common form of encapsulation: a private field with public methods that control access to it.

```csharp
private decimal _balance;

public void Deposit(decimal amount)
{
    if (amount <= 0)
    {
        Console.WriteLine($"Deposit failed: {amount:C} is not a valid deposit amount.");
        return;
    }

    _balance += amount;
}
```

Explanation:

- `_balance` is private, so code outside the class cannot directly change it.
- `Deposit` becomes the safe entry point for changing money in the account.
- The validation check prevents negative or zero deposits before the balance changes.
- `Withdraw` uses the same idea to stop overdrawing the account.

Main lesson: the class protects its own data instead of trusting outside code.

### EncapsulationDemo02 - Person age validation

This project uses a private field with a public method to validate a property-like value before storing it.

```csharp
private int _age;
public int Age => _age;

public void SetAge(int age)
{
    if (age < 0 || age > 120)
    {
        Console.WriteLine($"Age update failed: {age} is outside the valid range of 0 to 120.");
        return;
    }

    _age = age;
}
```

Explanation:

- `_age` cannot be assigned directly from `Program.cs`.
- `Age` is read-only from outside the class, so other code can view it but not bypass validation.
- `SetAge` ensures the object never stores an impossible age like `-5` or `150`.

Main lesson: hiding direct access improves safety because all updates must follow the rules.

### EncapsulationDemo03 - Product stock control

This project introduces an auto-property with a private setter.

```csharp
public int Stock { get; private set; }

public void Sell(int amount)
{
    if (amount <= 0)
    {
        Console.WriteLine("Sale failed: amount must be greater than 0.");
        return;
    }

    if (amount > Stock)
    {
        Console.WriteLine("Sale failed: not enough stock available.");
        return;
    }

    Stock -= amount;
}
```

Explanation:

- `Stock` has a public getter so outside code can read the current quantity.
- The private setter stops code outside the class from doing `product.Stock = -100`.
- `Sell` and `AddStock` become the only safe ways to change stock.

Main lesson: a private setter is useful when a value should be visible but not freely editable.

### EncapsulationDemo04 - Student grade manager

This project protects a private collection and exposes only safe methods.

```csharp
private readonly List<int> _grades = [];

public void AddGrade(int grade)
{
    if (grade < 0 || grade > 100)
    {
        Console.WriteLine($"Grade rejected: {grade} is not between 0 and 100.");
        return;
    }

    _grades.Add(grade);
}
```

Explanation:

- The grade list stays private, so outside code cannot insert invalid grades directly.
- `AddGrade` is the controlled access point that enforces the business rule.
- `GetAverage` and `PrintGrades` let the class share useful results without exposing the list itself.

Main lesson: private collections prevent accidental or invalid changes from outside the class.

### EncapsulationDemo05 - Rectangle with controlled dimensions

This project uses private fields and validated methods to keep object dimensions valid.

```csharp
private double _width;
private double _height;

public double Area => _width * _height;

public void SetWidth(double width)
{
    if (width <= 0)
    {
        Console.WriteLine($"Width update failed: {width} must be greater than 0.");
        return;
    }

    _width = width;
}
```

Explanation:

- `_width` and `_height` are hidden from outside code.
- `SetWidth` and `SetHeight` stop invalid values before they reach the object.
- `Area` is read-only and computed from the current valid dimensions.

Main lesson: encapsulation protects object state by preventing impossible dimensions such as zero or negative size.

### EncapsulationDemo06 - Car speed control

This project shows how encapsulation can enforce safe numeric limits.

```csharp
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
}
```

Explanation:

- `_currentSpeed` is private so other code cannot set it to unsafe values.
- `Accelerate` and `Brake` keep speed inside the valid range of `0` to `200`.
- Even if a large amount is passed in, the class clamps the final result to a safe value.

Main lesson: encapsulation is useful for enforcing real-world rules on object state.

### EncapsulationDemo07 - Employee salary privacy

This project focuses on sensitive data that should not be directly exposed.

```csharp
private decimal _salary;

public void IncreaseSalary(decimal percentage)
{
    if (percentage < 0)
    {
        Console.WriteLine("Salary update failed: percentage cannot be negative.");
        return;
    }

    decimal increaseAmount = _salary * (percentage / 100m);
    _salary += increaseAmount;
}
```

Explanation:

- `_salary` is private because salary is sensitive data.
- Outside code cannot directly assign a new salary value.
- `IncreaseSalary` allows a controlled update using one clear business rule.
- `DisplayPublicInfo` hides salary, while `DisplayFullInfo` is available only for internal testing and learning.

Main lesson: encapsulation protects private information and reduces misuse.

### EncapsulationDemo08 - User account security

This project uses encapsulation to protect a password.

```csharp
private string _password;

public void ChangePassword(string currentPassword, string newPassword)
{
    if (_password != currentPassword)
    {
        Console.WriteLine("Password change failed: current password is incorrect.");
        return;
    }

    if (newPassword.Length < 8)
    {
        Console.WriteLine("Password change failed: new password must be at least 8 characters long.");
        return;
    }

    _password = newPassword;
}
```

Explanation:

- The password is hidden inside the class.
- `Login` checks whether a password matches without exposing the stored value.
- `ChangePassword` requires the correct current password and a minimum length for the new one.

Main lesson: encapsulation is important when handling security-related data.

### EncapsulationDemo09 - Library book availability

This project uses a public getter with controlled state changes.

```csharp
public bool IsAvailable { get; private set; } = true;

public void BorrowBook()
{
    if (!IsAvailable)
    {
        Console.WriteLine($"Cannot borrow \"{Title}\": the book is already borrowed.");
        return;
    }

    IsAvailable = false;
}
```

Explanation:

- `IsAvailable` can be read from outside the class.
- The private setter prevents outside code from changing availability manually.
- `BorrowBook` and `ReturnBook` keep the state transitions logical.

Main lesson: when state changes must follow a workflow, only the class should control them.

### EncapsulationDemo10 - Shopping cart with protected collection

This project demonstrates how to protect a list by not returning the raw collection.

```csharp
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
}
```

Explanation:

- `_items` stays private, so outside code cannot do `cart.Items.Clear()` or add bad values directly.
- `AddItem` and `RemoveItem` validate input before the collection changes.
- `ItemCount` gives useful information without exposing internal structure.

Main lesson: protecting a collection helps preserve class rules and prevents uncontrolled edits.

### EncapsulationDemo11 - Device configuration with constructor rules

This project combines constructor initialization with validated methods.

```csharp
public string DeviceName { get; }
private readonly string _serialNumber;
private int _batteryLevel;

public Device(string deviceName, string serialNumber, int batteryLevel)
{
    DeviceName = deviceName;
    _serialNumber = serialNumber;
    _batteryLevel = Math.Clamp(batteryLevel, 0, 100);
}
```

Explanation:

- `DeviceName` must be supplied when the object is created.
- `_serialNumber` is private and read-only after construction.
- `_batteryLevel` is protected by `Charge` and `UseBattery`, which keep it between `0` and `100`.

Main lesson: encapsulation works well with constructors to guarantee a safe starting state and safe future updates.

### EncapsulationDemo12 - Bad design vs encapsulated design

This project compares a poor design with a safer design.

Bad design snippet:

```csharp
public class BadBankAccount
{
    public string OwnerName = string.Empty;
    public decimal Balance;
}
```

Encapsulated design snippet:

```csharp
public class BankAccount
{
    public string OwnerName { get; }
    private decimal _balance;

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine($"Deposit failed: {amount:C} is not valid.");
            return;
        }

        _balance += amount;
    }
}
```

Explanation:

- `BadBankAccount` allows any code to create invalid data, such as a negative balance.
- The improved `BankAccount` hides the balance and forces every update through validation logic.
- `Program.cs` shows both approaches so students can see the difference clearly.

Main lesson: encapsulation is not just style. It actively prevents invalid state and makes classes safer to use.

## Summary of Encapsulation Techniques Used

These projects use several common encapsulation patterns:

- private fields with public methods
- read-only public access with private setters
- private collections with helper methods
- controlled constructor initialization
- validation before state changes
- protected handling of sensitive data

If you want, I can also add:

- a small solution file that includes all 12 projects
- per-project `README.md` files inside each folder
- a comparison table showing which encapsulation technique each demo uses
