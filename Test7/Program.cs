// 1. Role of Constructors in Software Development
// Introduction
//
// In object-oriented programming (OOP), a constructor is a special method of a class that is automatically invoked when an object of the class is created. Constructors help initialize an object's state and are fundamental in ensuring correct object creation and behavior.
//
// How Constructors Contribute
//
// Object Initialization
//
// Constructors provide a standardized way to initialize an object with default or user-defined values.
//
// They ensure that all essential properties are set before the object is used, preventing runtime errors due to uninitialized variables.
//
// Example:
//
// public class BankAccount
// {
//     public string AccountNumber { get; set; }
//     public double Balance { get; set; }
//
//     // Constructor
//     public BankAccount(string accountNumber, double initialBalance)
//     {
//         AccountNumber = accountNumber;
//         Balance = initialBalance;
//     }
// }
//
//
// Here, every bank account object is guaranteed to have a valid account number and initial balance.
//
// Code Reliability
//
// By encapsulating initialization logic in a constructor, developers reduce the risk of inconsistent object states.
//
// Constructors can include validation checks to ensure only valid data is assigned, improving software reliability.
//
// Example:
//
// public class Student
// {
//     public string Name { get; }
//     public int Age { get; }
//
//     public Student(string name, int age)
//     {
//         if (age < 0)
//             throw new ArgumentException("Age cannot be negative");
//         Name = name;
//         Age = age;
//     }
// }
//
//
// This prevents creating a Student object with invalid data.
//
// Maintainability and Code Reuse
//
// Constructors reduce the need for repetitive initialization code across the program.
//
// Overloaded constructors allow flexibility in object creation without changing the rest of the codebase.
//
// Example:
//
// public class Book
// {
//     public string Title { get; }
//     public string Author { get; }
//     public double Price { get; }
//
//     // Default constructor
//     public Book() 
//     {
//         Title = "Unknown";
//         Author = "Unknown";
//         Price = 0.0;
//     }
//
//     // Parameterized constructor
//     public Book(string title, string author, double price)
//     {
//         Title = title;
//         Author = author;
//         Price = price;
//     }
// }
//
// Real-World Use Cases of Constructors
//
// Banking Software: Creating customer accounts with validated details to prevent inconsistencies.
//
// E-commerce Systems: Initializing product objects with name, price, and stock details when the product is added to the inventory.
//
// Game Development: Initializing player objects with attributes like health, level, and score, ensuring proper game logic at runtime.
//
// 2. Research on OOP Principle: Encapsulation
// Introduction
//
// Encapsulation is one of the core principles of OOP. It refers to the practice of restricting access to the internal state (fields) of an object and exposing only necessary behavior through methods (getters/setters). Encapsulation improves modularity, security, and maintainability of software systems.
//
// Classes and Objects
//
// Class: A blueprint for creating objects; defines properties and methods.
//
// Object: An instance of a class that contains actual values and can perform actions defined by its class.
//
// Example of Encapsulation in C#:
//
// public class Employee
// {
//     private double salary; // Private field
//
//     public void SetSalary(double value)
//     {
//         if (value >= 0)
//             salary = value;
//     }
//
//     public double GetSalary()
//     {
//         return salary;
//     }
// }
//
//
// Here, salary is hidden and can only be accessed safely through SetSalary and GetSalary.
//
// Benefits
//
// Protects data from unauthorized access and accidental modification.
//
// Simplifies code maintenance and enhances modularity.
//
// Real-World Use Cases
//
// Bank Account Management: Only methods can modify balance, preventing arbitrary changes to the account.
//
// Online Shopping Cart: Items and quantities are encapsulated to prevent invalid operations and ensure accurate billing.
//
// References
//
// Microsoft Docs: Constructors (C# Programming Guide)
//
// TutorialsPoint: OOP Concepts in C#
//
// GeeksforGeeks: Encapsulation in C#
//
// Balagurusamy, E. Programming with C#, 2018.