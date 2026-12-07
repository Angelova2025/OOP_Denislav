namespace denkata_git_hub
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StudentTicket ticket = new StudentTicket(
               "Разходка сред звездите",
               6.00,
               "СУ „Йордан Йовков“"
           );

            ticket.PrintStudentTicket();
        }
    }
}
