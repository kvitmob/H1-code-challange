// Løsning 2: race og lyd ligger i egenskaber i stedet for mange klasser.
// Fordele: færre klasser, nemt at ændre tekst eller tilføje flere racer.
// Ulemper:
public abstract class Animal
{
    public abstract void MakeSound();
}

public class Dog : Animal
{
    public string Breed { get; set; }
    public string Sound { get; set; }

    public override void MakeSound()
    {
        Console.WriteLine($"{Breed} (Dog): {Sound}");
    }
}

public class Cat : Animal
{
    public string Breed { get; set; }
    public string Sound { get; set; }

    public override void MakeSound()
    {
        Console.WriteLine($"{Breed} (Cat): {Sound}");
    }
}

public class Program
{
    public static void Main()
    {
        List<Animal> animals = new List<Animal>
        {
          new Dog { Breed = "Usual dog", Sound = "Vov!"},
          new Cat { Breed = "Usual Cat", Sound = "Miav!"},
          new Dog { Breed = "Collie", Sound = "Vov-vov!"},
          new Dog { Breed = "Labrador", Sound = "Vuf!"},
          new Cat { Breed = "Maine Coon", Sound = "Mee-miav!"},
          new Cat { Breed = "Egyptian Mau", Sound = "miav-miav!"},  
        };
        foreach (Animal animal in animals)
        {
            animal.MakeSound();
        } 

    }
}
