using System.Runtime.CompilerServices;

namespace OOP_Denis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LibrarianRobot librarian = new LibrarianRobot("Bukwi");
            DeliveryRobot Delivery = new DeliveryRobot("Roli");

            librarian.Introduce(librarian.Name);
            librarian.FindBook("The Little Prince");

            Delivery.Introduce(Delivery.Name);
            Delivery.DeliverTo(204);
        }
    }
}
