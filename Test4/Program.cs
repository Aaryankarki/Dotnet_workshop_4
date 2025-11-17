namespace Test4;

class Program
{
    static void Main(string[] args)
    {
        Player defaultPlayer = new Player();
            

        defaultPlayer.playerName = "AmitHero";
        defaultPlayer.level = 1;
        defaultPlayer.health = 100;

        
        Console.WriteLine("\nDefault Constructor Object:");
        Console.WriteLine($"Name: {defaultPlayer.playerName}, Level: {defaultPlayer.level}, Health: {defaultPlayer.health}");

        
        Player paramPlayer = new Player("pratyushX", 5, 250);

       
        Console.WriteLine("\nParameterized Constructor Object:");
        Console.WriteLine($"Name: {paramPlayer.playerName}, Level: {paramPlayer.level}, Health: {paramPlayer.health}");

        Console.ReadLine();
    }
}