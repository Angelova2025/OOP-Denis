namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ticket ticket = new StudentTicket("Разходка сред звездите", "СУ 'Йордан Йовков'", 6.00m);
            ticket.PrintTicket(ticket.ShowName,ticket.Price);

            StudentTicket student = (StudentTicket)ticket;
            Console.WriteLine($"School {student.SchoolName}");
        }
    }
}
