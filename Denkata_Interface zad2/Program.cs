namespace ConsoleApp11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IDelivery delivery = new BicycleDelivery();
            delivery.Deliver("ул. Роза 5");
            delivery = new CarDelivery();
            delivery.Deliver("ул. Липа 12");
        }
    }
}
