namespace Denkata_Interface_zad5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IRobot[] robots =
            {
                new CleaningRobot("Роби"),
                new LibraryRobot("Бук"),
                new CleaningRobot("Искра"),
            };

            foreach (IRobot robot in robots)
            {
                robot.Work();
            }
        }
    }
}
