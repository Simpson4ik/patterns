using System;
using System.Collections.Generic;
using System.Text;

namespace Lab02_Patterns.Task2_AbstractFactory
{
    public interface ITechFactory
    {
        ILaptop CreateLaptop();
        INetbook CreateNetbook();
        IEBook CreateEBook();
        ISmartphone CreateSmartphone();
    }
}
