Console.WriteLine("I dag skal du gaette et tal mellem A og B værdi. Skriv dit gaet eller stop, hvis du vil stoppe spillet:");
Console.WriteLine("Skriv A værdi: ");
int a = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Skriv B værdi: ");
int b = Convert.ToInt32(Console.ReadLine());
int hemmeligTal = Random.Shared.Next(a, b);

string ClearRead()
{
   return (Console.ReadLine() ?? "").ToLower().Trim();
}

Console.WriteLine($"Nu skal du gaette et tal mellem {a} og {b}");
string input = ClearRead();

while (input != "stop")
{
    if (int.TryParse(input, out int gaet))
    {
        if (gaet == hemmeligTal)
        {
        Console.WriteLine("Tillyke, dit gaet er rigtig!");
        break;
        }

        else if (gaet > hemmeligTal)
        {
            Console.WriteLine("Gættet var højt");
        }

        else if (gaet < hemmeligTal)
        {
            Console.WriteLine("Gættet var lavt");
        }

        else
        {
        Console.WriteLine("Det var forkert, prøv igen :");
        }
         
    }
    else
    {
        Console.WriteLine("Du skal skrive et tal!");
    }
    input = ClearRead(); 

}

if (input == "stop")
{
    Console.WriteLine("Farvel");
}



