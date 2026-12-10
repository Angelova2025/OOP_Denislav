using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp11
{
    internal class BicycleDelivery : IDelivery
    {
        public void Deliver(string address)
        {
            Console.WriteLine("Доставка с велосипед до: " + address);
        }
    }
}
