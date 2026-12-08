using System;
using System.Collections.Generic;
using System.Text;

namespace Task2
{
    internal class StudentTicket : Ticket
    {
        private string schoolName;

        public string SchoolName { get; set; }

        public StudentTicket(string schoolName, string showName, decimal price) : base(showName, price) 
        {
            SchoolName = schoolName;
        }

        public void PrintStudentTicket(string showName, decimal price, string schoolName)
        {
            Console.WriteLine($"School: {schoolName}");
        }
    }
}
