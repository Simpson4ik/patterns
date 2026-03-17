using Lab02_Patterns;
using System;
using System.Collections.Generic;
using System.Text;
namespace Lab02_Patterns.Task1_FactoryMethod
{
    public class PremiumSubscription : ISubscription
    {
        public decimal MonthlyFee => 350.0m;
        public int MinPeriodMonths => 3;
        public List<string> Channels => new List<string> { "Усі базові", "Усі освітні", "Setanta Sports", "HBO", "Netflix Original" };

        public void ShowDetails()
        {
            Console.WriteLine($"Преміум підписка Ціна: {MonthlyFee} грн/міс | Мін. період: {MinPeriodMonths} міс. | Канали: {string.Join(", ", Channels)}");
        }
    }
}
