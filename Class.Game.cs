//step 5
enum Species
{
    Human,
    Goblin,
    Unicorn,
    Dwarf
}

//step 1 & step 5
abstract class Character
{
    public string Name { get; set; }
    public int Health { get; private set; }
    public Species Species { get; set; }

    public void SayName()
    {
        Console.WriteLine(Name);
    }

    public Character(string name, int health, Species species)
    {
        Name = name;
        Species = species;

        if (health < 0)
        {
            Health = 0;
        }
        else if (health > 100)
        {
            Health = 100;
        }
        else
        {
            Health = health;
        }
    }

    public bool HealthIncrease(int amount)
    {
        if (amount <= 0)
        {
            return false;
        }

        Health += amount;

        if (Health > 100)
        {
            Health = 100;
        }

        return true;
    }

    public bool HealthDecrease(int amountD)
    {
        if (amountD <= 0)
        {
            return false;
        }

        Health -= amountD;

        if (Health < 0)
        {
            Health = 0;
        }

        return true;
    }
}

//step 2
class Game
{
    private List<Character> characters = new List<Character>();

    public void AddCharacter(Character character)
    {
        characters.Add(character);
    }

    public void SayAllNames()
    {
        foreach (Character character in characters)
        {
            character.SayName();
        }
    }
}

//step 3
class Magical : Character
{
    public Magical(string name, int health, Species species) : base(name, health, species) { }
}

class Living : Character
{
    public Living(string name, int health, Species species) : base(name, health, species) { }
}

class Undead : Character
{
    public Undead(string name, int health, Species species) : base(name, health, species) { }
}

class Mechanical : Character
{
    public Mechanical(string name, int health, Species species) : base(name, health, species) { }
}

class Program
{
    static void Main()
    {
        Game game = new Game();

        Character wizard = new Magical("Wizard", 100, Species.Human);
        Character thief = new Living("Thief", 80, Species.Goblin);
        Character vampire = new Undead("Vampire", 90, Species.Human);
        Character clockworkPaladin = new Mechanical("ClockworkPaladin", 100, Species.Goblin);
        Character unicornVampire = new Undead("UnicornVampire", 95, Species.Unicorn);
        Character dwarfWizard = new Magical("Dwarf Wizard", 100, Species.Dwarf);

        game.AddCharacter(wizard);
        game.AddCharacter(thief);
        game.AddCharacter(vampire);
        game.AddCharacter(clockworkPaladin);
        game.AddCharacter(unicornVampire);
        game.AddCharacter(dwarfWizard);

        game.SayAllNames();
    }
}