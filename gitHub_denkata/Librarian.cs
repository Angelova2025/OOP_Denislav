using System;
using System.Collections.Generic;
using System.Text;

namespace gitHub_denkata
{
    internal class Librarian : Robot
    {
     public Librarian(string name) : base(name) 
        {

        }

        public void FindBook(string title)
        {
            Console.WriteLine($"Namerih knigata {title}.");
        }
    }
}
