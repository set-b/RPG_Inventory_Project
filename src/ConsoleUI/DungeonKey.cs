namespace ConsoleUI;
using System;

partial class Program
{
    public class DungeonKey : Consumable
    {
        public DungeonKey(string name, int quantity)
        {
            Name = name;
            Quantity = quantity;
        }

        public override void Use()
        {
            if (Quantity > 0)
            {
                Console.WriteLine("Door Unlocked!");
                Discard();
            }
        }

        public override void Discard()
        {
            Quantity--;
        }
    }
}

