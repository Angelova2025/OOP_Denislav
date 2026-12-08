using System;
using System.Collections.Generic;
using System.Text;

namespace Denkata_zad_3
{
    internal class Character
    {
        public string Name { get; set; }

        public Character(string name)
        {
            Name = name;
        }

        public virtual void Speak()
        {
            Console.WriteLine($"{Name}: Готов съм за приключение!");
        }
    }
}
