using System;
using System.Collections.Generic;
using System.Text;

namespace Lab02_Patterns.Task2_AbstractFactory
{
    public class KiaomiLaptop : ILaptop { public void ShowDetails() => Console.WriteLine("Ноутбук: Kiaomi MiBook"); }
    public class KiaomiNetbook : INetbook { public void ShowDetails() => Console.WriteLine("Нетбук: Kiaomi MiNetbook"); }
    public class KiaomiEBook : IEBook { public void ShowDetails() => Console.WriteLine("Електронна книга: Kiaomi MiReader"); }
    public class KiaomiSmartphone : ISmartphone { public void ShowDetails() => Console.WriteLine("Смартфон: Kiaomi 14 Pro"); }

    public class KiaomiFactory : ITechFactory
    {
        public ILaptop CreateLaptop() => new KiaomiLaptop();
        public INetbook CreateNetbook() => new KiaomiNetbook();
        public IEBook CreateEBook() => new KiaomiEBook();
        public ISmartphone CreateSmartphone() => new KiaomiSmartphone();
    }
}
