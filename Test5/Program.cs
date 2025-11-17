using Microsoft.VisualBasic.CompilerServices;
using Test5;

namespace Test5
{

    enum DayType
    {
        Weekday,
        Weekend
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter a day: ");
        string inputDay = Console.ReadLine().Trim();
        DayType  dayType;

        if (inputDay == "Friday" || inputDay == "Saturday")
        {
            dayType = DayType.Weekend;
        }
        else
        {
            dayType = DayType.Weekday;
        }
        Console.WriteLine($"It is: {dayType}");

       
        Book firstBook = new Book("C# Basics", "Aaryan Karki", 29.99);
            
        
        Book secondBook = firstBook with { Title = "Advanced C#", Price = 49.99 };

        // Print the first object
        Console.WriteLine("\nFirst Book:");
        Console.WriteLine(firstBook);

        // Deconstruct second object
        var (title, author, price) = secondBook;
        Console.WriteLine("\nSecond Book Deconstructed:");
        Console.WriteLine($"Title: {title}, Author: {author}, Price: {price}");


    }
}