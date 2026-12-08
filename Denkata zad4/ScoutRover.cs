using System;
using System.Collections.Generic;
using System.Text;

namespace Denkata_zad4
{
    internal class ScoutRover : Rover
    {
        public bool CameraOn { get; set; }

        public ScoutRover(string name, int energy, bool cameraOn)
            : base(name, energy)
        {
            CameraOn = cameraOn;
        }

        public override int GetEnergyCost(int distance)
        {
            if (CameraOn)
            {
                return distance + 5;
            }
            else
            {
                return distance;
            }
        }
    }
}
