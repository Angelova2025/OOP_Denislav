using System;
using System.Collections.Generic;
using System.Text;

namespace denkata_git_hub
{
    internal class StudentTicket : Ticket
    {
        public string SchoolName { get; set; }

        public StudentTicket(string showName, double price,
            string schoolName) : base(showName, price)
        {
            SchoolName = schoolName;
        }

        public void PrintStudentTicket()
        {
            PrintTicket();
            Console.WriteLine($"Училище: {SchoolName}");
        }
    }
}
