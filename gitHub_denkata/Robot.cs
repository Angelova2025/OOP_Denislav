using System;
using System.Collections.Generic;
using System.Text;

namespace gitHub_denkata
{
    internal class Robot
    {
        public string Name { get; set; }

        public Robot(string name)
        {
            Name = name;
        }

        public void Introduce()
        {
            Console.WriteLine($"Az sum robot {Name}");
        }
    }
}
