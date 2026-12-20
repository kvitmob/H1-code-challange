// step 5: перечисление возможных рас (фиксированный список, чтобы нельзя было написать любую строку)
enum Species
{
    Human,
    Goblin,
    Unicorn,
    Dwarf
}

//================================================================================================================================
//================================================================================================================================
//================================================================================================================================


// step 6: контракт для профессий — любой класс с IOccupation обязан иметь метод Do(Character)
interface IOccupation
{
    void Do(Character character);
}

// Конкретные профессии: каждая реализует Do по-своему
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
        // Лечит переданного персонажа на 15 HP (внутри сработает защита от превышения 100)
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

//================================================================================================================================
//================================================================================================================================
//================================================================================================================================


// step 1, 5 & 6: базовый абстрактный класс — создать просто Character нельзя, только его наследников
abstract class Character
{
    public string Name { get; set; }
    // private set — читать здоровье можно снаружи, а менять только через методы внутри Character
    public int Health { get; private set; }
    public Species Species { get; set; }
    // Список всех профессий, назначенных конкретному персонажу
    private List<IOccupation> occupations = new List<IOccupation>();

    public void SayName()
    {
        Console.WriteLine(Name);
    }

    // Добавляет профессию в список персонажа
    public void AddOccupation(IOccupation occupation)
    {
        occupations.Add(occupation);
    }

    // По очереди запускает все профессии персонажа, передавая самого себя (this)
    public void DoOccupations()
    {
        foreach (IOccupation occupation in occupations)
        {
            occupation.Do(this);
        }
    }

    // Конструктор: задаёт имя, расу и ограничивает стартовое здоровье в пределах 0..100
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

    // Увеличивает HP: игнорирует <= 0 и не даёт подняться выше 100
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

    // Уменьшает HP: игнорирует <= 0 и не даёт опуститься ниже 0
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

//================================================================================================================================
//================================================================================================================================
//================================================================================================================================

// step 2 & 6: контейнер для всех персонажей игры
class Game
{
    private List<Character> characters = new List<Character>();

    public void AddCharacter(Character character)
    {
        characters.Add(character);
    }

    // Заставляет каждого персонажа в списке назвать своё имя
    public void SayAllNames()
    {
        foreach (Character character in characters)
        {
            character.SayName();
        }
    }

    // Запускает выполнение всех профессий у каждого персонажа в игре
    public void DoAllOccupations()
    {
        foreach (Character character in characters)
        {
            character.DoOccupations();
        }
    }
}


//================================================================================================================================
//================================================================================================================================
//================================================================================================================================

// step 3: подклассы Character — пока отличаются только типом, логику просто передают в базовый конструктор (: base(...))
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


//================================================================================================================================
//================================================================================================================================
//================================================================================================================================


class Program
{
    static void Main()
    {
        // Создаём объект игры, который будет хранить всех персонажей
        Game game = new Game();

        // Создаём персонажей разных типов и рас, и навешиваем им профессии
        Character wizard = new Magical("Wizard", 100, Species.Human);
        wizard.AddOccupation(new Healer());

        // Одному персонажу можно дать несколько профессий — у thief их две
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

        // Регистрируем всех персонажей в игре
        game.AddCharacter(wizard);
        game.AddCharacter(thief);
        game.AddCharacter(vampire);
        game.AddCharacter(clockworkPaladin);
        game.AddCharacter(unicornVampire);
        game.AddCharacter(dwarfWizard);
        game.AddCharacter(livingGoblinBlacksmith);
        game.AddCharacter(undeadUnicornNecromancer);

        // Запускаем вывод имён и выполнение всех профессий
        game.SayAllNames();
        game.DoAllOccupations();
    }
}