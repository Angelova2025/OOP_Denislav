using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Denkata_zad_3
{
    internal class Wizard : Character
    {
        public Wizard(string name) : base(name)
        {
        }

        public override void Speak()
        {
            Console.WriteLine($"{Name}: Лунен лъч, покажи ни пътя!");
        }
    }
}
