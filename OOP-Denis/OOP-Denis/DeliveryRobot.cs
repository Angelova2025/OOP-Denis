using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Denis
{
    internal class DeliveryRobot : Robot
    {
        private int room;

        public int Room {  get { return room; } }

        public DeliveryRobot(string name) : base(name) 
        {
            room = 204;
            this.Name = name;
        }

        public void DeliverTo(int room) 
        {
            Console.WriteLine($"Delivered to room {Room}");
        }
    }
}
