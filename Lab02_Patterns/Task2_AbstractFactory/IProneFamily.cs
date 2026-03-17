using System;
using System.Collections.Generic;
using System.Text;

namespace Lab02_Patterns.Task2_AbstractFactory
{
    public class IProneLaptop : ILaptop { public void ShowDetails() => Console.WriteLine("Ноутбук: IProne MacBok"); }
    public class IProneNetbook : INetbook { public void ShowDetails() => Console.WriteLine("Нетбук: IProne MacBok Air"); }
    public class IProneEBook : IEBook { public void ShowDetails() => Console.WriteLine("Електронна книга: IProne IReader"); }
    public class IProneSmartphone : ISmartphone { public void ShowDetails() => Console.WriteLine("Смартфон: IProne 15"); }
    
    public class IProneFactory : ITechFactory
    {
        public ILaptop CreateLaptop() => new IProneLaptop();
        public INetbook CreateNetbook() => new IProneNetbook();
        public IEBook CreateEBook() => new IProneEBook();
        public ISmartphone CreateSmartphone() => new IProneSmartphone();
    }
}
