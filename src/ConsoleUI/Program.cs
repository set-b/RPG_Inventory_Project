namespace ConsoleUI;

using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

partial class Program
{
    static void Main(string[] args)
    {
        List<IItem> inventory = [];
        Sword lilSword = new Sword("lil' sword", 1, 1, 10);

        lilSword.EquipmentStatusChanged += LilSword_EquipmentStatusChanged;

        Sword anotherLilSword = new Sword("lil' sword", 1, 1, 10);

        AddItemToInventory(lilSword, inventory);
        AddItemToInventory(anotherLilSword, inventory);

        DungeonKey dungeonKey = new("mini boss key",1);
        SpecialStone specialStone = new("north stone", "this stone always guides you true north!");

        AddItemToInventory(dungeonKey, inventory);

        Console.ReadLine();
    }

    private static void LilSword_EquipmentStatusChanged(object sender, bool e)
    {
        var sword = (Sword)sender;
        Console.WriteLine($"Equipment status for {sword.Name}: {e}");
    }

    public static void AddItemToInventory(IItem item, List<IItem> inventory)
    {
        bool itemExists = false;
        foreach (IItem storedItem in inventory)
        {
            if (storedItem.Name == item.Name)
            {
                storedItem.Quantity++;
                itemExists = true;
                break;
            }
        }

        if (itemExists == false)
        {
            inventory.Add(item);
        }
    }
}

