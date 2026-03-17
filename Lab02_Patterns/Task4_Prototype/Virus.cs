using System;
using System.Collections.Generic;
using System.Text;

namespace Lab02_Patterns.Task4_Prototype
{
    public class Virus : ICloneable
    {
        public double Weight { get; set; }
        public int Age { get; set; }
        public string Name { get; set; }
        public string Species { get; set; }
        public List<Virus> Children { get; set; }

        public Virus(double weight, int age, string name, string species)
        {
            Weight = weight;
            Age = age;
            Name = name;
            Species = species;
            Children = new List<Virus>();
        }

        public void AddChild(Virus child)
        {
            Children.Add(child);
        }
        public object Clone()
        {
            Virus clonedVirus = (Virus)this.MemberwiseClone();

            clonedVirus.Children = new List<Virus>();
            foreach (var child in this.Children)
            {
                clonedVirus.Children.Add((Virus)child.Clone());
            }

            return clonedVirus;
        }

        public void ShowInfo(int generation = 1)
        {
            
            Console.WriteLine($" Вірус: {Name} | Вид: {Species} | Вік: {Age} | Вага: {Weight}");

            foreach (var child in Children)
            {
                child.ShowInfo(generation + 1);
            }
        }
    }
}
