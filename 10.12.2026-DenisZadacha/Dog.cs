using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace _10._12._2026_DenisZadacha
{
    internal class Dog : IAnimal
    {   
        public void MakeSound()
        {
            Console.WriteLine("BARK BARK");
        }
    }
}
