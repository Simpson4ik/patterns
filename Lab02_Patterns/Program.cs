using Lab02_Patterns.Task1_FactoryMethod;
using Lab02_Patterns.Task1_FactoryMethod.Lab2_Patterns;
using Lab02_Patterns.Task2_AbstractFactory;
using Lab02_Patterns.Task3_Singleton;
using Lab02_Patterns.Task4_Prototype;
using Lab02_Patterns.Task5_Builder;
using System;
using System.Text;

namespace Lab02_Patterns
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            RunFactoryMethodTask();
            RunAbstractFactoryTask();
            RunSingletonTask();
            RunPrototypeTask();
            RunBuilderTask();

            Console.ReadLine();
        }


        private static void RunFactoryMethodTask()
        {
            Console.WriteLine(" Фабричний метод");
            SubscriptionFactory webSite = new WebSite();
            SubscriptionFactory mobileApp = new MobileApp();
            SubscriptionFactory managerCall = new ManagerCall();

            webSite.PurchaseSubscription("domestic");
            Console.WriteLine();
            mobileApp.PurchaseSubscription("educational");
            Console.WriteLine();
            managerCall.PurchaseSubscription("premium");
        }

        private static void RunAbstractFactoryTask()
        {
            Console.WriteLine("\n Абстрактна фабрика");
            ITechFactory iproneFactory = new IProneFactory();
            ITechFactory kiaomiFactory = new KiaomiFactory();
            ITechFactory balaxyFactory = new BalaxyFactory();

            CreateAndShowDevices(iproneFactory, "IProne");
            CreateAndShowDevices(kiaomiFactory, "Kiaomi");
            CreateAndShowDevices(balaxyFactory, "Balaxy");
        }

        private static void RunSingletonTask()
        {
            Console.WriteLine("\n Одинак");
            Console.WriteLine("Спроба 1: отримання екземпляра auth1...");
            Authenticator auth1 = Authenticator.Instance;

            Console.WriteLine("Спроба 2: отримання екземпляра auth2...");
            Authenticator auth2 = Authenticator.Instance;

            auth1.AuthenticateUser("Sasha_Voloshyn");

            if (ReferenceEquals(auth1, auth2))
                Console.WriteLine("Результат - auth1 та auth2 - це один і той самий екземпляр.");
            else
                Console.WriteLine("Результат - створено різні екземпляри.");
        }

        private static void RunPrototypeTask()
        {
            Console.WriteLine("\n Прототип ");
            Virus grandParent = new Virus(1.5, 10, "COVID-19", "Coronaviridae");
            Virus parent1 = new Virus(1.2, 5, "Alpha", "Coronaviridae");
            Virus parent2 = new Virus(1.3, 4, "Beta", "Coronaviridae");

            grandParent.AddChild(parent1);
            grandParent.AddChild(parent2);
            parent1.AddChild(new Virus(0.9, 1, "Omicron", "Coronaviridae"));

            Console.WriteLine("Оригінальне сімейство вірусів");
            grandParent.ShowInfo();

            Virus clonedGrandParent = (Virus)grandParent.Clone();
            clonedGrandParent.Name = "COVID-19 (клон)";
            clonedGrandParent.Children[0].Name = "Alpha (клон)";
            clonedGrandParent.Children[0].Children[0].Name = "Omicron (клон)";

            Console.WriteLine("\n Клоноване сімейство вірусів");
            clonedGrandParent.ShowInfo();

            Console.WriteLine("\n Перевірка оригіналу після зміни клону");
            grandParent.ShowInfo();
        }

        private static void RunBuilderTask()
        {
            Console.WriteLine("\n Будівельник");
            Director director = new Director();

            HeroBuilder heroBuilder = new HeroBuilder();
            director.ConstructRobotSlayerHero(heroBuilder);
            Character dreamHero = heroBuilder.GetCharacter();

            EnemyBuilder enemyBuilder = new EnemyBuilder();
            director.ConstructRobotOverlord(enemyBuilder);
            Character worstEnemy = enemyBuilder.GetCharacter();

            dreamHero.ShowInfo();
            worstEnemy.ShowInfo();
        }

        private static void CreateAndShowDevices(ITechFactory factory, string brandName)
        {
            Console.WriteLine($"\n Замовлення техніки бренду {brandName}");
            ILaptop laptop = factory.CreateLaptop();
            INetbook netbook = factory.CreateNetbook();
            IEBook ebook = factory.CreateEBook();
            ISmartphone smartphone = factory.CreateSmartphone();

            laptop.ShowDetails();
            netbook.ShowDetails();
            ebook.ShowDetails();
            smartphone.ShowDetails();
        }
    }
}