// See https://aka.ms/new-console-template for more information

using System;

class Program
{
    static void Main()
    {
        // Prompt for Name
        Console.Write("Enter your name: ");
        string? name = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Invalid input: Name cannot be empty.");
            return;
        }

        // Prompt for City
        Console.Write("Enter your city: ");
        string? city = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(city))
        {
            Console.WriteLine("Invalid input: City cannot be empty.");
            return;
        }

        // Prompt for Age
        Console.Write("Enter your age: ");
        string? ageText = Console.ReadLine()?.Trim();
        bool validAge = int.TryParse(ageText, out int age);

        if (!validAge || age < 0 || age > 120)
        {
            Console.WriteLine("Invalid input: Age must be a number between 0 and 120.");
            return;
        }

        // Print labeled profile using interpolation
        Console.WriteLine("\n--- Profile ---");
        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Age: {age}");
        Console.WriteLine($"City: {city}");

        // Stretch Idea (extra feature)
        Console.WriteLine($"\nHello {name}, welcome from {city}!");
    }
}

