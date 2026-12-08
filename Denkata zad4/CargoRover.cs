using System;
using System.Collections.Generic;
using System.Text;

namespace Denkata_zad4
{
    internal class CargoRover : Rover
    {
        public int CargoKg { get; set; }

        public CargoRover(string name, int energy, int cargoKg)
            : base(name, energy)
        {
            CargoKg = cargoKg;
        }

        public override int GetEnergyCost(int distance)
        {
            return 2 * distance + CargoKg;
        }
    }
}
