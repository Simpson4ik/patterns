using System;
using System.Collections.Generic;
using System.Text;

namespace Lab02_Patterns.Task5_Builder
{
    public class Character
    {
        public string Name { get; set; }
        public double Height { get; set; }
        public string Build { get; set; }
        public string HairColor { get; set; }
        public string EyeColor { get; set; }
        public string Clothing { get; set; }
        public List<string> Inventory { get; set; } = new List<string>();
        public List<string> Deeds { get; set; } = new List<string>(); // Для списку добрих чи злих справ

        public void ShowInfo()
        {
            Console.WriteLine($"\n Персонаж: {Name} ");
            Console.WriteLine($"Зріст: {Height} см | Статура: {Build} | Волосся: {HairColor} | Очі: {EyeColor}");
            Console.WriteLine($"Одяг: {Clothing}");
            Console.WriteLine($"Інвентар: {string.Join(", ", Inventory)}");
            Console.WriteLine($"Справи: {string.Join(", ", Deeds)}");
        }
    }

    public interface ICharacterBuilder
    {
        ICharacterBuilder SetName(string name);
        ICharacterBuilder SetHeight(double height);
        ICharacterBuilder SetBuild(string build);
        ICharacterBuilder SetHairColor(string color);
        ICharacterBuilder SetEyeColor(string color);
        ICharacterBuilder SetClothing(string clothing);
        ICharacterBuilder AddInventory(string item);
        Character GetCharacter();
    }
}
