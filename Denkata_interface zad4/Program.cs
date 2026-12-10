namespace Denkata_interface_zad4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ITicket student = new StudentTicket();
            ITicket regular = new RegularTicket();

            int studentPrice = student.CalculatePrice(3);
            int regularPrice = regular.CalculatePrice(2);

            Console.WriteLine($"Ученически билети: {studentPrice} лв");
            Console.WriteLine($"Стандартни билети: {regularPrice} лв");
            Console.WriteLine($"Общо за групата: {studentPrice + regularPrice} лв");
        }
    }
}
