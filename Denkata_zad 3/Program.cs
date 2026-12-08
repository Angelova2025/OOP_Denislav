namespace Denkata_zad_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Character hero = new Character("Лео");
            Dragon dragon = new Dragon("Искро");
            Wizard wizard = new Wizard("Мира");

            hero.Speak();
            dragon.Speak();
            wizard.Speak();
        }
    }
}
