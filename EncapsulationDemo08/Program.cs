namespace EncapsulationDemo08;

public class UserAccount
{
    public string Username { get; }

    // The password is private so outside code cannot read or replace it directly.
    private string _password;

    public UserAccount(string username, string password)
    {
        Username = username;
        _password = password;
    }

    public bool Login(string password)
    {
        return _password == password;
    }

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
        Console.WriteLine("Password changed successfully.");
    }
}

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("Encapsulation Demo 08 - User Account Security");
        Console.WriteLine();

        UserAccount account = new("student01", "password123");

        Console.WriteLine($"Login with wrong password: {account.Login("wrongpass")}");
        Console.WriteLine($"Login with correct password: {account.Login("password123")}");
        Console.WriteLine();

        account.ChangePassword("wrongpass", "newsecure123");
        account.ChangePassword("password123", "short");
        account.ChangePassword("password123", "newsecure123");

        Console.WriteLine();
        Console.WriteLine($"Login with old password: {account.Login("password123")}");
        Console.WriteLine($"Login with new password: {account.Login("newsecure123")}");
    }
}
