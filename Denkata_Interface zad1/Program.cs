namespace ConsoleApp10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IAnimal dog = new Dog();
            IAnimal cat = new Cat();

            dog.Makesound();
            cat.Makesound();
        }
    }
}
