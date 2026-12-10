using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp11
{
    internal class CarDelivery : IDelivery
    {
        public void Deliver(string address)
        {
            Console.WriteLine("Доставка с автомобил до: " + address);
        }
    
    }
}
