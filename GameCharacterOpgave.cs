

//step 5
enum Species
{
    Human,
    Goblin,
    Unicorn,
    Dwarf
}

//step 6
interface IOccupation
{
    void Do(Character character);
}

class Blacksmith : IOccupation
{
    public void Do(Character character)
    {
        Console.WriteLine($"{character.Name} smeder udstyr.");
    }
}

class Necromancer : IOccupation
{
    public void Do(Character character)
    {
        Console.WriteLine($"{character.Name} rejser de døde.");
    }
}

class Healer : IOccupation
{
    public void Do(Character character)
    {
        character.HealthIncrease(15);
        Console.WriteLine($"{character.Name} heler (HP: {character.Health}).");
    }
}

class Carpenter : IOccupation
{
    public void Do(Character character)
    {
        Console.WriteLine($"{character.Name} bygger i træ.");
    }
}

//step 1, 5 & 6
abstract class Character
{
    public string Name { get; set; }
    public int Health { get; private set; }
    public Species Species { get; set; }
    private List<IOccupation> occupations = new List<IOccupation>();

    public void SayName()
    {
        Console.WriteLine(Name);
    }

    public void AddOccupation(IOccupation occupation)
    {
        occupations.Add(occupation);
    }

    public void DoOccupations()
    {
        foreach (IOccupation occupation in occupations)
        {
            occupation.Do(this);
        }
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

//step 2 & 6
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

    public void DoAllOccupations()
    {
        foreach (Character character in characters)
        {
            character.DoOccupations();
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
        wizard.AddOccupation(new Healer());

        Character thief = new Living("Thief", 80, Species.Goblin);
        thief.AddOccupation(new Carpenter());
        thief.AddOccupation(new Healer());

        Character vampire = new Undead("Vampire", 90, Species.Human);
        vampire.AddOccupation(new Necromancer());

        Character clockworkPaladin = new Mechanical("ClockworkPaladin", 100, Species.Dwarf);
        clockworkPaladin.AddOccupation(new Blacksmith());

        Character unicornVampire = new Undead("UnicornVampire", 95, Species.Unicorn);
        unicornVampire.AddOccupation(new Necromancer());

        Character dwarfWizard = new Magical("Dwarf Wizard", 100, Species.Dwarf);
        dwarfWizard.AddOccupation(new Healer());

        Character livingGoblinBlacksmith = new Living("Living goblin blacksmith", 85, Species.Goblin);
        livingGoblinBlacksmith.AddOccupation(new Blacksmith());

        Character undeadUnicornNecromancer = new Undead("Undead unicorn necromancer", 90, Species.Unicorn);
        undeadUnicornNecromancer.AddOccupation(new Necromancer());

        game.AddCharacter(wizard);
        game.AddCharacter(thief);
        game.AddCharacter(vampire);
        game.AddCharacter(clockworkPaladin);
        game.AddCharacter(unicornVampire);
        game.AddCharacter(dwarfWizard);
        game.AddCharacter(livingGoblinBlacksmith);
        game.AddCharacter(undeadUnicornNecromancer);

        game.SayAllNames();
        game.DoAllOccupations();
    }
}