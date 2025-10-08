namespace ConsoleUI;
using System;

public class Sword : Equippable
{
    public int AttackPoints { get; set; } = Random.Shared.Next(1, 10);
    public int Sharpness { get; set; } = Random.Shared.Next(10);
    public Sword(string name, int quantity, int attackPoints, int sharpness)
    {
        Name = name;
        Quantity = quantity;
        AttackPoints = attackPoints;
        Sharpness = sharpness;
    }

    public override void Effect()
    {
        if (IsEquipped == true)
        {
            Console.WriteLine($"{Name} increases attack stat by {AttackPoints} points!");
        }
    }

    public override void Discard()
    {
        if (IsEquipped == false)
        {
            if (Quantity > 0)
                Quantity--;
        }
        else
        {
            Console.WriteLine($"Cannot disard equipped item: {Name}!");
        }
    }

    public override void Equip()
    {
        base.Equip();   
    }

    public override void Unequip()
    {
        base.Unequip();
    }

    public override void Use()
    {
        if (IsEquipped == true)
        {
            Console.WriteLine($"Swung {Name} for {AttackPoints + Sharpness} of damage!");
            if (Sharpness > 0)
            {
                Sharpness--;
            }
        }
    }
}
