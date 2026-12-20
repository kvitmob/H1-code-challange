int hemmeligTal = 7;
Console.WriteLine("I dag skal du gaette et tal. Skriv dit gaet eller stop, hvis du vil stoppe spillet:");

string ClearRead()
{
   return (Console.ReadLine() ?? "").ToLower().Trim();
}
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



