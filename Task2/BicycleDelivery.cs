using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Task2
{
    internal class BicycleDelivery : IDelivery
    {
        public void Deliver(string address) 
        {
            Console.WriteLine("Delivery with a card to Street rosa 5");
        }
    }
}
