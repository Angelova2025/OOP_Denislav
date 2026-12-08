using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Denkata_zad_3
{
    internal class Dragon : Character
    {
        public Dragon(string name) : base(name)
        {
        }

        public override void Speak()
        {
            Console.WriteLine($"{Name}: Пазете си шапките, ще бълвам огън!");
        }
    }
}
