using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace OOP_Denis
{
    internal class LibrarianRobot : Robot
    {
        private string title;

        public string Title { get { return title; } set; }

        public LibrarianRobot(string name) : base(name)
        {
            name = "Lee2";
            this.Name = name;
        }

        public void FindBook(string title) 
        {
            Console.WriteLine($"I found the book{title}");
        }
    }
}
