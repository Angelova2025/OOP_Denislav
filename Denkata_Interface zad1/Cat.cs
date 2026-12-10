using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp10
{
    internal class Cat : IAnimal
    {
        public void Makesound()
        {
            Console.WriteLine("Meow!");
        }
    }
}
