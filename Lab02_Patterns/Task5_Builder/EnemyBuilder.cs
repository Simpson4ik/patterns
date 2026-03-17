using System;
using System.Collections.Generic;
using System.Text;

namespace Lab02_Patterns.Task5_Builder
{
    public class EnemyBuilder : ICharacterBuilder
    {
        private Character _enemy = new Character();

        public ICharacterBuilder SetName(string name) { _enemy.Name = name; return this; }
        public ICharacterBuilder SetHeight(double height) { _enemy.Height = height; return this; }
        public ICharacterBuilder SetBuild(string build) { _enemy.Build = build; return this; }
        public ICharacterBuilder SetHairColor(string color) { _enemy.HairColor = color; return this; }
        public ICharacterBuilder SetEyeColor(string color) { _enemy.EyeColor = color; return this; }
        public ICharacterBuilder SetClothing(string clothing) { _enemy.Clothing = clothing; return this; }
        public ICharacterBuilder AddInventory(string item) { _enemy.Inventory.Add(item); return this; }

        public EnemyBuilder AddEvilDeed(string deed)
        {
            _enemy.Deeds.Add($"[Зла справа] {deed}");
            return this;
        }

        public Character GetCharacter() => _enemy;
    }
}
