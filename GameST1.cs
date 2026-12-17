abstract class Character
{
    public abstract string Name { get; set; }
    public abstract int Health { get; private set;}
    public void SayName()
    {
        Console.WriteLine(Name);
    }

    public Character(string name, int health)
    {
        Name = name;
        if (Health < 0)
        {
            Health = 0;
        }
        else if (Health > 0)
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

        if (amount > 100)
        {
            Health = 100;
            return true;
        } 
    }

    public bool HealthDecrease(int amountD)
    {
        if (amountD <= 0)
        {
            return false;
        }
        Health -= amountD;

        if (amountD < 100)
        {
            Health = 0;
            return true;
        } 
    }
    
    
        
    


}

class Game
{
    private List<Character> characters = new List<Character>();
    
}
