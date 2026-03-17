using Lab02_Patterns;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab02_Patterns.Task1_FactoryMethod
{
    public class EducationalSubscription : ISubscription
    {
        public decimal MonthlyFee => 100.0m;
        public int MinPeriodMonths => 6;
        public List<string> Channels => new List<string> { "Discovery", "National Geographic", "History", "Megogo Освіта" };

        public void ShowDetails()
        {
            Console.WriteLine($"Освітня підписка Ціна: {MonthlyFee} грн/міс | Мін. період: {MinPeriodMonths} міс. | Канали: {string.Join(", ", Channels)}");
        }
    }
}