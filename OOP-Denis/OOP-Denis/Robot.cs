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
            this.name = name;
        }

        public void Introduce(string name) 
        {
            Console.WriteLine($"I am a robot {name}");
        }
    }
}
