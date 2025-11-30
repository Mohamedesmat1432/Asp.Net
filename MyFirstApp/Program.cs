using System;
using Newtonsoft.Json;
using Services;
using Microsoft.Extensions.Logging;

class Program
{
    static void Main(string[] args)
    {
        using var loggerFactory = loggerFactory.Create(builder =>
        {
            builder
                .AddConsole()
                .SetMinimumLevel(LogLevel.Information);
        });
        var logger = loggerFactory.CreateLogger<Program>();
    
        logger.LogInformation("Application started.");
        logger.LogWarning("This is a warning message.");
        logger.LogError("This is an error message.");
        logger.LogCritical("This is a critical message.");
        logger.LogDebug("This is a debug message.");
        logger.LogTrace("This is a trace message.");

        Console.WriteLine("Hello, World!");

        var person = new { Name = "Ali", Age = 28 };
        string json = JsonConvert.SerializeObject(person);
        Console.WriteLine("Serialized JSON: " + json);

        var helloService = new HelloService();
        string greeting = helloService.SayHello("Ali");
        Console.WriteLine(greeting);

        Console.WriteLine("Enter your name:");
        string name = Console.ReadLine();
        Console.WriteLine($"Welcome, {name}!");

        Console.WriteLine("Enter your age:");
        int age = int.Parse(Console.ReadLine());
        Console.WriteLine($"You are {age} years old.");
        var userService = new UserService();
        int birthYear = userService.GetBirthYear(age);
        Console.WriteLine($"You were born in {birthYear}.");
    }
}