using System;

namespace ConsoleUI;

public abstract class Equippable : IItem, IEquippable
{
    public event EventHandler<bool> EquipmentStatusChanged;
    public string Name { get; set; }
    public int Quantity { get; set; }

    public bool IsEquipped { get; set; }

    public virtual void Discard()
    {
    }

    public virtual void Effect()
    {
    }

    public virtual void Equip()
    {
        if (Quantity > 0)
        {
            IsEquipped = true;
            EquipmentStatusChanged?.Invoke(this, IsEquipped);
        }
        
    }

    public virtual void Unequip()
    {
        IsEquipped = false;
        EquipmentStatusChanged?.Invoke(this, IsEquipped);
    }

    public virtual void Use()
    {
    }
}


