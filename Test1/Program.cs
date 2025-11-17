namespace Test;

class Program
{
    static void Main(string[] args)
    {
        Student std1 = new  Student();
        std1.name = "Aaryan Karki";
        std1.age = 20;
        std1.gender = "Male";
        
        Student std2 = new  Student();
        std2.name = "Pratyush Thapa";
        std2.age = 21;
        std2.gender = "Male";
        

Console.Out.WriteLine("Name: "+std1.name);
Console.Out.WriteLine("Age: "+std1.age);    
Console.Out.WriteLine("Gender: "+std1.gender);

Console.Out.WriteLine("Name: "+std2.name);
Console.Out.WriteLine("Age: "+std2.age);    
Console.Out.WriteLine("Gender: "+std2.gender);


Console.Out.WriteLine("College Name: " + Student.collegeName);
    }
}