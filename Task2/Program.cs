namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IDelivery bicycle = new BicycleDelivery();
            IDelivery car = new CarDelivery();

            bicycle.Deliver("STREET ROSA 5");
            car.Deliver("STREET LIPA 12");
        }
    }
}
