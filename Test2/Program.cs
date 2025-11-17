namespace Test2;

class Program
{
    static void Main(string[] args)
    {
        Calculator cal = new Calculator();

      
        cal.PrintWelcome();

        int sum = cal.Add(10, 20);
        Console.WriteLine("Addition = " + sum);


        int mul1 = cal.Multiply(5, 4); 
        int mul2 = cal.Multiply(7);    

        Console.WriteLine("Multiplication (5 * 4) = " + mul1);
        Console.WriteLine("Multiplication (7 * default 1) = " + mul2);
    }
}