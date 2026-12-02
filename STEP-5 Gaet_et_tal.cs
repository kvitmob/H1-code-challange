//Begge grænse tal kan have den samme værdi😟
Console.WriteLine("I dag skal du gaette et tal mellem A og B værdi. Skriv dit gaet eller stop, hvis du vil stoppe spillet:");
Thread.Sleep(3000);
Console.WriteLine("Skriv A værdi: ");

string ClearRead()
{
    return (Console.ReadLine() ?? "").ToLower().Trim();
}

string a = ClearRead();
int A;

while (!int.TryParse(a, out A))
{
    Console.WriteLine("Du skal skrive et tal!");
    Thread.Sleep(2000);
    Console.WriteLine("Skriv A værdi:");
    a = ClearRead();
    

}


Console.WriteLine("Skriv B værdi: ");
string b = ClearRead();
int B;

while (!int.TryParse(b, out B))
{
    Console.WriteLine("Du skal skrive et tal! ");
    Thread.Sleep(2000);
    Console.WriteLine("Skriv B værdi:");
    b = ClearRead();

}

int hemmeligTal = Random.Shared.Next(A, B);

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

        else if (gaet > B || gaet < A)
        {
            Console.WriteLine($"Tallet {gaet} rammer ikke range {A}-{B}");  //MANGLER I FLOWCHART =========================😶‍🌫️😶‍🌫️😶‍🌫️=============================================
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
        Thread.Sleep(2000);
        Console.WriteLine("Dit gaet?:");

    }
    input = ClearRead(); 

}

if (input == "stop")
{
    Console.WriteLine($"Svaret var {hemmeligTal} ");
    Console.WriteLine("Farvel");
}



