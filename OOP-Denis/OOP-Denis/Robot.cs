using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Denis
{
    internal class Robot
    {
        private string name;

        public string Name { get { return name; } set; }

        
        public Robot(string name)
        {
            name = "Lee";
            Name = name;
            this.name = Name;
        }

        public void Introduce() 
        {
            Console.WriteLine($"I am a robot {Name}");
        }
    }
}
