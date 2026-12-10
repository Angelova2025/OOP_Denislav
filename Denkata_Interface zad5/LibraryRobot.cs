using System;
using System.Collections.Generic;
using System.Text;

namespace Denkata_Interface_zad5
{
    internal class LibraryRobot : IRobot
    {
        private string name;

        public LibraryRobot(string name)
        {
            this.name = name;
        }

        public void Work()
        {
            Console.WriteLine($"{name} е подрежда книги.");
        }
    }
}
