using Lab02_Patterns;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab02_Patterns.Task1_FactoryMethod
{
    namespace Lab2_Patterns
    {
        public abstract class SubscriptionFactory
        {
            public abstract ISubscription CreateSubscription(string type);

            public void PurchaseSubscription(string type)
            {
                ISubscription subscription = CreateSubscription(type);
                if (subscription != null)
                {
                    subscription.ShowDetails();
                }
            }
        }

        public class WebSite : SubscriptionFactory
        {
            public override ISubscription CreateSubscription(string type)
            {
                Console.WriteLine(" Обробка покупки через Вебсайт. Застосовано стандартні умови.");
                return type.ToLower() switch
                {
                    "domestic" => new DomesticSubscription(),
                    "educational" => new EducationalSubscription(),
                    "premium" => new PremiumSubscription(),
                    _ => throw new ArgumentException("Невідомий тип підписки")
                };
            }
        }
        public class MobileApp : SubscriptionFactory
        {
            public override ISubscription CreateSubscription(string type)
            {
                Console.WriteLine(" Обробка покупки через Мобільний додаток. Нараховано бонуси за використання додатку!");
                return type.ToLower() switch
                {
                    "domestic" => new DomesticSubscription(),
                    "educational" => new EducationalSubscription(),
                    "premium" => new PremiumSubscription(),
                    _ => throw new ArgumentException("Невідомий тип підписки")
                };
            }
        }
        public class ManagerCall : SubscriptionFactory
        {
            public override ISubscription CreateSubscription(string type)
            {
                Console.WriteLine(" Обробка покупки через Дзвінок Менеджеру. Менеджер пропонує додатковий канал у подарунок.");
                return type.ToLower() switch
                {
                    "domestic" => new DomesticSubscription(),
                    "educational" => new EducationalSubscription(),
                    "premium" => new PremiumSubscription(),
                    _ => throw new ArgumentException("Невідомий тип підписки")
                };
            }
        }
    }
}
