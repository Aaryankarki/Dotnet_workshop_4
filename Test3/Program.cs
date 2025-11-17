namespace Task3;

class Program
{
    static void Main(string[] args)
    {
        ParameterDemo demo = new ParameterDemo();

   
        int myNumber = 5;
        Console.WriteLine("Original number: " + myNumber);
        demo.Increase(ref myNumber);
        Console.WriteLine("After Increase: " + myNumber);

     
        demo.GetFullName(out string fullName);
        Console.WriteLine("Full Name: " + fullName);

        
        int total = demo.SumAll(1, 2, 3, 4, 5);
        Console.WriteLine("Sum of all numbers: " + total);

        Console.ReadLine();
    }
}