using System;
using System.Collections.Generic;
using System.Text;

namespace Denkata_zad4
{
    internal abstract class Rover
    {
        public string Name { get; set; }
        public int Energy { get; set; }

        public Rover(string name, int energy)
        {
            Name = name;
            Energy = energy;
        }

        public abstract int GetEnergyCost(int distance);

        public void Travel(int distance)
        {
            int cost = GetEnergyCost(distance);

            if (Energy >= cost)
            {
                Energy = Energy - cost;

                Console.WriteLine(
                    $"{Name} достигна модула. Оставаща енергия: {Energy}.");
            }
            else
            {
                int missing = cost - Energy;

                Console.WriteLine(
                    $"{Name} остава на място. Не достигат {missing} единици енергия.");
            }
        }
    }
}
