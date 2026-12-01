int hemmeligTal = 7;
Console.WriteLine("I dag skal du gaette et tal. Skriv dit gaet:");
string input = Console.ReadLine();
int gaet = Convert.ToInt32(input);
if (hemmeligTal == gaet)
{
    Console.WriteLine("Tillyke, dit gaet er rigtig!");
}
else
{
    Console.WriteLine("Det er forkert");
}
