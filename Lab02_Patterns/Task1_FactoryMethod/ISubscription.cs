using System;
using System.Collections.Generic;
using System.Text;

namespace Lab02_Patterns
{
    public interface ISubscription
    {
        decimal MonthlyFee { get; }
        int MinPeriodMonths { get; }
        List<string> Channels { get; }
        void ShowDetails();
    }
}
