using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp10
{
    internal class Dog : IAnimal
    {
        public void Makesound()
        {
            Console.WriteLine("Bau Bau!");
        }
    }
}
