namespace _10._12._2026_DenisZadacha
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IAnimal animal = new Dog();
            animal.MakeSound();

            animal = new Cat();
            animal.MakeSound();
        }
    }
}
