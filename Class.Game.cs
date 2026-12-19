//step 5
enum Species
{
    Human,
    Goblin,
    Unicorn,
    Dwarf
}

enum Occupations
{
    BlackSmith, 
    Necromancer,
    Healer
}

//step 1 & step 5
abstract class Character
{
    public string Name { get; set; }
    public int Health { get; private set; }
    public Species Species { get; set; }
    public Occupations Occupations { get; set; }

    public void SayName()
    {
        Console.WriteLine(Name);
    }

    public Character(string name, int health, Species species, Occupations occupations)
    {
        Name = name;
        Species = species;
        Occupations = occupations;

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
    private List<Character> characters = new List<Character>(); //en kollektion, der kan indeholde alle characters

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
    public Magical(string name, int health, Species species, Occupations occupations) : base(name, health, species, occupations ) { }
}

class Living : Character
{
    public Living(string name, int health, Species species, Occupations occupations) : base(name, health, species, occupations) { }
}

class Undead : Character
{
    public Undead(string name, int health, Species species, Occupations occupations) : base(name, health, species, occupations) { }
}

class Mechanical : Character
{
    public Mechanical(string name, int health, Species species, Occupations occupations) : base(name, health, species, occupations) { }
}

class Program
{
    static void Main()
    {
        Game game = new Game();

        Character wizard = new Magical("Wizard", 100, Species.Human, Occupations.Healer);
        Character thief = new Living("Thief", 80, Species.Goblin, Occupations.Necromancer);
        Character vampire = new Undead("Vampire", 90, Species.Human, Occupations.Necromancer);
        Character clockworkPaladin = new Mechanical("ClockworkPaladin", 100, Species.Goblin, Occupations.BlackSmith);
        Character unicornVampire = new Undead("UnicornVampire", 95, Species.Unicorn, Occupations.BlackSmith);
        Character dwarfWizard = new Magical("Dwarf Wizard", 100, Species.Dwarf, Occupations.Healer);

        game.AddCharacter(wizard);
        game.AddCharacter(thief);
        game.AddCharacter(vampire);
        game.AddCharacter(clockworkPaladin);
        game.AddCharacter(unicornVampire);
        game.AddCharacter(dwarfWizard);

        game.SayAllNames();
    }
}