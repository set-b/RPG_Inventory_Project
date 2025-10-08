namespace ConsoleUI;

public interface IItem
{
    string Name { get; set; }
    int Quantity { get; set; }
    void Use();
    void Discard();
}


