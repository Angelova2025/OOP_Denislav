namespace gitHub_denkata
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Librarian librarian = new Librarian("Bukvi");
            librarian.Introduce();

            librarian.FindBook("Malkiqt princ");

            DeliveryRobot delivery = new DeliveryRobot("Roli");
            delivery.Introduce();

            delivery.DeliveryTo(204);
        }
    }
}
