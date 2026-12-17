while (true)
{
    Console.Clear();
    spillet();
    if (!igen())
    {
        break;
    }
}

static string ClearRead()
{
    return (Console.ReadLine() ?? "").ToLower().Trim();
}

static void Bedømmelse()
{
    int karakter;
    while (true)
    {
        Console.WriteLine("Hvordan vil du bedømme dette spil fra 1 til 10");
        string rateInput = ClearRead();
        if (!int.TryParse(rateInput, out karakter))
        {
            Console.WriteLine("Du skal skrive et tal fra 1 til 10");
        }
        else if (karakter != 10)
        {
            Console.WriteLine("Spillet var ikke så slem altså");
            continue;
        }
        else
        {
            Console.WriteLine("Selvfølgelig er spillet 10 ud af 10! Tak for dit ærlig svar! Vi var ikke i tvivl om, at du virkelig nød dette spil.");
            break;
        }
    }
}

static bool igen()
{
   Console.WriteLine("Vil du spille igen ja/nej?");
   string svar = ClearRead();
   while (svar != "ja" && svar != "nej")
    {
        Console.WriteLine("Skriv ja/nej");
        svar = ClearRead();
    } 
    return svar == "ja";
}

static void spillet()
{
    Console.WriteLine("I dag skal du gaette et tal mellem A og B vaerdi. Skriv dit gaet eller \x1b[31mstop\x1b[0m, hvis du vil stoppe spillet:");
    Thread.Sleep(3000);
    Console.WriteLine("Skriv A vaerdi: ");
    string a = ClearRead();
    int A;
    while (!int.TryParse(a, out A))
    {
        Console.WriteLine("\x1b[31mDu skal skrive et tal!\x1b[0m");
        Thread.Sleep(2000);
        Console.WriteLine("Skriv A vaerdi:");
        a = ClearRead();
    }
    Console.WriteLine("Skriv B vaerdi: ");
    string b = ClearRead();
    int B;

    while (!int.TryParse(b, out B) || B <= A)
    {
        if (!int.TryParse(b, out B))
        {
            Console.WriteLine("Du skal skrive et tal!:");
        }
        else
        {
            Console.WriteLine("B skal være større og ikke lige med A");
        }
        b = ClearRead();
    }
    
    int hemmeligTal = Random.Shared.Next(A, B + 1);
    Console.WriteLine($"Nu skal du gaette et tal mellem {A} og {B}");
    string input = ClearRead();

    int forsøg = 0;

    while (input != "stop")
    {
        if (int.TryParse(input, out int gaet))
        {
            forsøg ++;
            if (gaet == hemmeligTal)
            {
                Console.WriteLine($"Tillyke, dit gaet er rigtig! Det tog {forsøg} forsøg.");
                Bedømmelse();
                return;
            }
            else if (gaet < A || gaet > B)
            {
                Console.WriteLine($"\x1b[31mTallet {gaet} rammer ikke range {A}-{B}\x1b[0m \n Dit gaet?:"); 
            }                   
            else if (gaet > hemmeligTal)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Gaettet var højt");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("Gaettet var lavt");
            }
            
        }
        else
        {
            Console.WriteLine("\x1b[31mDu skal skrive et tal!\x1b[0m");
            Thread.Sleep(2000);
            Console.WriteLine("Dit gaet?:");
        }
            input = ClearRead();
        
        
    }
}




