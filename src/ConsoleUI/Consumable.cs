namespace ConsoleUI;

public abstract class Consumable : IItem
{
    public string Name {  get; set; }
    public int Quantity { get; set; }

    public virtual void Use()
    {
    }

    public virtual void Discard()
    {

    }
}


