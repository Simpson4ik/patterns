using Lab02_Patterns;

namespace Lab02_Patterns
{
    public class DomesticSubscription : ISubscription
    {
        public decimal MonthlyFee => 150.0m;
        public int MinPeriodMonths => 1;
        public List<string> Channels => new List<string> { "1+1", "ICTV", "Новий канал", "СТБ" };

        public void ShowDetails()
        {
            Console.WriteLine($"Домашня підписка Ціна: {MonthlyFee} грн/міс | Мін. період: {MinPeriodMonths} міс. | Канали: {string.Join(", ", Channels)}");
        }
    }
}