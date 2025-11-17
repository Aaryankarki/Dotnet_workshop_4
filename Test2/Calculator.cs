namespace Test2;

public class Calculator
{
    public void PrintWelcome()
    {
        Console.Out.WriteLine("Welcome to the Calculator");
    }

    public int Add(int num1, int num2)
    { 
        int num3=num1 + num2;
      return num3;
        
    }
    public int Multiply(int num1, int num2=1)
    {
        int num3=num1 * num2;
        return num3;
        
    }
}