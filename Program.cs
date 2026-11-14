using System.Security.Cryptography;

while (true)
{
    Console.WriteLine("=== PASSWORD GENERATOR ===");
    Console.WriteLine("1 - Generate password");
    Console.WriteLine("2 - Exit");
    string choice = Console.ReadLine() ?? "";

    if (choice == "1")
    {
        // --- ask for password length ---
        Console.WriteLine("Enter password length (8-32):");
        string lengthText = Console.ReadLine() ?? "";
        int length;
        while (!int.TryParse(lengthText, out length) || length < 8 || length > 32)
        {
            Console.WriteLine("Invalid length! Enter a number from 8 to 32:");
            lengthText = Console.ReadLine() ?? "";
        }
        Console.WriteLine("Include digits? (y/n):");
        string includeDigits = Console.ReadLine() ?? "";

        while (includeDigits != "y" && includeDigits != "n")
        {
            Console.WriteLine("Type 'y' or 'n':");
            includeDigits = Console.ReadLine() ?? "";
        }

        Console.WriteLine("Include special characters? (y/n):");
        string includeSpecial = Console.ReadLine() ?? "";

        while (includeSpecial != "y" && includeSpecial != "n")
        {
            Console.WriteLine("Type 'y' or 'n':");
            includeSpecial = Console.ReadLine() ?? "";
        }

        string charPool = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

        if (includeDigits == "y")
            charPool += "0123456789";
        if (includeSpecial == "y")
            charPool += "!@#$%^&*()-_=+[]{}|;:,.<>?";
       
        string password = "";
        for (int i = 0; i < length; i++)
        {
            int randomIndex = RandomNumberGenerator.GetInt32(charPool.Length);
            password += charPool[randomIndex];
        }
        Console.WriteLine($"Generated password: {password}");


    }
    else if (choice == "2")
        break;
    else
    {
        Console.WriteLine("No such option!");
        continue;
    }
   

}
