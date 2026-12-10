using System;
using System.Collections.Generic;
using System.Text;

namespace Denkata_Interface_zad5
{
    internal class CleaningRobot : IRobot
    {
        private string name;

        public CleaningRobot(string name)
        {
            this.name = name;
        }

        public void Work()
        {
            Console.WriteLine($"{name} мие пода.");
        }
    }
}
