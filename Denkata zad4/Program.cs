namespace Denkata_zad4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Rover> rovers = new List<Rover>();

            rovers.Add(new CargoRover("Атлас", 40, 12));
            rovers.Add(new ScoutRover("Искра", 15, true));
            rovers.Add(new CargoRover("Болт", 18, 3));

            foreach (Rover rover in rovers)
            {
                rover.Travel(10);
            }
        }
    }
}
