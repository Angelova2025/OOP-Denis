using System;
using System.Collections.Generic;
using System.Text;

namespace Task2
{
    internal class CarDelivery : IDelivery
    {
        public void Deliver(string address)
        {
            Console.WriteLine("Delivery with a car to Street Lipa 12");
        }
    }
}
