using System;
using System.Collections.Generic;
using System.Text;

namespace Task2
{
    internal class Ticket
    {
        private string showName;

        public string ShowName { get; set; }

        private decimal price;
        
        public decimal Price { get; set; }

        public Ticket(string showName, decimal price) 
        {
            ShowName = showName;
            Price = price;
        }

        public void PrintTicket(string showName, decimal price, string schoolName) 
        {
            Console.WriteLine($"Projection: {showName}");
            Console.WriteLine($"Price: {price:F2} euro");
        }


    }
}
