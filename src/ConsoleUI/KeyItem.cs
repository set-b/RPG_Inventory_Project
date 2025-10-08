namespace ConsoleUI;

public abstract class KeyItem : IEquippable
{
    public  string Name { get; set; }
    public virtual void Effect()
    {
    }

    public virtual void Equip()
    {
    }

    public virtual void Unequip()
    {
    }
}


