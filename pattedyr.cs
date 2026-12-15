// Løsning 1: klasser i lag med arv
// Fordele: compiler tjekker typer, og vi kalder MakeSound på alle uden switch.
// Ulemper: mange klasser hvis der kommer mange racer, gentagen kode.
public abstract class Animal
{
    public abstract void MakeSound();
}

public class Dog : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Dog: Vov!");
    }
}

public class Cat : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Cat: Miav!");
    }
}

public class Collie : Dog
{
    public override void MakeSound()
    {
        Console.WriteLine("Collie: Vov-vov!");
    }
}

public class Labrador : Dog
{
    public override void MakeSound()
    {
        Console.WriteLine("Labrador: Vuf!");
    }
}

public class MaineCoon : Cat
{
    public override void MakeSound()
    {
        Console.WriteLine("MaineCoon: Mrr-miav!");
    }
}

public class EgyptianMau : Cat
{
    public override void MakeSound()
    {
        Console.WriteLine("EgyptianMau: Miav-miav-miav!");
    }
}

public class Program
{
    public static void Main()
    {
        List<Animal> animals = new List<Animal>
        {
            new Dog(),
            new Cat(),
            new Collie(),
            new Labrador(),
            new MaineCoon(),
            new EgyptianMau()
        };

        foreach (Animal animal in animals)
        {
            animal.MakeSound();
        }
    }
} 