using System;
using System.Collections.Generic;
using System.Text;

namespace Lab02_Patterns.Task5_Builder
{
    public class HeroBuilder : ICharacterBuilder
    {
        private Character _hero = new Character();

        public ICharacterBuilder SetName(string name) { _hero.Name = name; return this; }
        public ICharacterBuilder SetHeight(double height) { _hero.Height = height; return this; }
        public ICharacterBuilder SetBuild(string build) { _hero.Build = build; return this; }
        public ICharacterBuilder SetHairColor(string color) { _hero.HairColor = color; return this; }
        public ICharacterBuilder SetEyeColor(string color) { _hero.EyeColor = color; return this; }
        public ICharacterBuilder SetClothing(string clothing) { _hero.Clothing = clothing; return this; }
        public ICharacterBuilder AddInventory(string item) { _hero.Inventory.Add(item); return this; }

        public HeroBuilder AddGoodDeed(string deed)
        {
            _hero.Deeds.Add($"[Добра справа] {deed}");
            return this;
        }

        public Character GetCharacter() => _hero;
    }
}
