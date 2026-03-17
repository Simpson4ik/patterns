using System;
using System.Collections.Generic;
using System.Text;

namespace Lab02_Patterns.Task2_AbstractFactory
{
    public class BalaxyLaptop : ILaptop { public void ShowDetails() => Console.WriteLine("Ноутбук: Balaxy Book"); }
    public class BalaxyNetbook : INetbook { public void ShowDetails() => Console.WriteLine("Нетбук: Balaxy Book Lite"); }
    public class BalaxyEBook : IEBook { public void ShowDetails() => Console.WriteLine("Електронна книга: Balaxy E-Reader"); }
    public class BalaxySmartphone : ISmartphone { public void ShowDetails() => Console.WriteLine("Смартфон: Balaxy S24"); }
    
    public class BalaxyFactory : ITechFactory
    {
        public ILaptop CreateLaptop() => new BalaxyLaptop();
        public INetbook CreateNetbook() => new BalaxyNetbook();
        public IEBook CreateEBook() => new BalaxyEBook();
        public ISmartphone CreateSmartphone() => new BalaxySmartphone();
    }
}
