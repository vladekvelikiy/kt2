

public class Programm
{
    public static void Main(string[] args)
    {
        Warrior warrior = new("Georgiy", 10);
        warrior.UseAbility();
        warrior.UseAbility();
    } 
    
}


public abstract class Hero
{
    private string _name;
    private int _level;
    public string Name { get { return _name; } }
    public int Level { get { return _level; } }
    public abstract void UseAbility();
    public virtual void LevelUp()
    {
        if (_level < Gamesettings.Maxlevel)
        {
            _level++;
        }
        else { Console.WriteLine("Maxlevel"); }
    }
    public Hero(string name, int level){ _name = name; _level = level; }
}

public interface Imagic
{
    public void Magicspell(){}
}

public class Warrior : Hero, Imagic
{
    public Warrior(string name, int level) : base(name, level)
    {
    }
    public override void UseAbility()
    {
        Magicspell();
        LevelUp();
    }
    public void Magicspell()
    {
        Console.WriteLine("Cast Magicspell");
        Console.WriteLine(Level);
    }
}
public static class Gamesettings
{
    public static int Maxlevel = 100;
}
