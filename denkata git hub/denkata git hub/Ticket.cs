using System;
using System.Collections.Generic;
using System.Text;

namespace denkata_git_hub
{
    internal class Ticket
    {
        public string ShowName { get; set; }
        public double Price { get; set; }

        public Ticket(string showName, double price)
        {
            ShowName = showName;
            Price = price;
        }

        public void PrintTicket()
        {
            Console.WriteLine($"Прожекция: {ShowName}");
            Console.WriteLine($"Цена: {Price:F2} евро");
        }
    }
}
