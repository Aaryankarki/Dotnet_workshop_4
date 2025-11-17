namespace Test6;

class Program
{
    static void Main(string[] args)
    {
     
          
                    Console.Write("Enter marks obtained: ");
                    string marksInput = Console.ReadLine();

             
                    Console.Write("Enter total marks: ");
                    string totalInput = Console.ReadLine();

    
                    bool isMarksValid = int.TryParse(marksInput, out int marks);
                    bool isTotalValid = int.TryParse(totalInput, out int total);

                    if (!isMarksValid || !isTotalValid || total == 0)
                    {
                        Console.WriteLine("Invalid input. Please enter valid integers and total should not be zero.");
                        return;
                    }

                    
                    double percentage = marks / total * 100; 

                  
                    Console.WriteLine($"Percentage: {percentage}%");
                    
                    
                    //3. As in the code, there is double as the value type and we have applied integers division.
                   // The following can correct code as the type has be conversed.
                    // double percentage = (double)marks / total * 100;
                }
            
}