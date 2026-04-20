namespace EncapsulationDemo11;

public class Device
{
    public string DeviceName { get; }

    // Serial number is stored privately and cannot be changed from outside after construction.
    private readonly string _serialNumber;
    private int _batteryLevel;

    public int BatteryLevel => _batteryLevel;

    public Device(string deviceName, string serialNumber, int batteryLevel)
    {
        DeviceName = deviceName;
        _serialNumber = serialNumber;
        _batteryLevel = Math.Clamp(batteryLevel, 0, 100);
    }

    public void Charge(int amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Charge failed: amount must be greater than 0.");
            PrintState();
            return;
        }

        _batteryLevel = Math.Clamp(_batteryLevel + amount, 0, 100);
        Console.WriteLine($"Device charged by {amount}%.");
        PrintState();
    }

    public void UseBattery(int amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Battery use failed: amount must be greater than 0.");
            PrintState();
            return;
        }

        _batteryLevel = Math.Clamp(_batteryLevel - amount, 0, 100);
        Console.WriteLine($"Device used {amount}% battery.");
        PrintState();
    }

    public void PrintState()
    {
        Console.WriteLine($"Device: {DeviceName}, Serial Number: {_serialNumber}, Battery Level: {_batteryLevel}%");
        Console.WriteLine();
    }
}

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("Encapsulation Demo 11 - Device Configuration");
        Console.WriteLine();

        Device device = new("Tablet Pro", "SN-2026-001", 65);
        device.PrintState();

        device.UseBattery(20);
        device.UseBattery(80);
        device.UseBattery(-5);
        device.Charge(30);
        device.Charge(100);
        device.Charge(0);
    }
}
