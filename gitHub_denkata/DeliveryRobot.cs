using System;
using System.Collections.Generic;
using System.Text;

namespace gitHub_denkata
{
    internal class DeliveryRobot : Robot
    {
        public DeliveryRobot(string name) : base(name)
        {

        }
        public void DeliveryTo(int room)
        {
            Console.WriteLine($"Dostavih knigata v staq {room}");
        }
    }
}
