using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Enum_Task
{
    internal class Bus: Vehicle
    {
        public int PassengerCount;
        public Bus(int passengerCount,int year):base(year)
        {
            PassengerCount = passengerCount;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"{PassengerCount} {Year}");
        }
    }
}
