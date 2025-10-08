namespace ConsoleUI;
using System;

partial class Program
{
    public class SpecialStone : KeyItem
    {
        string EffectText {  get; set; }
        public SpecialStone(string name, string effect)
        {
            Name = name;
            EffectText = effect;
        }

        public override void Effect()
        {
            Console.WriteLine($"{EffectText}");
        }

        public override void Equip()
        {
            base.Equip();
        }

        public override void Unequip()
        {
            base.Unequip();
        }
    }
}

