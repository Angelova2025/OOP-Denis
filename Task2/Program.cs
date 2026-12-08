namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StudentTicket ticket = new StudentTicket("Разходка сред звездите", "СУ 'Йордан Йовков'", 6.00m);
            ticket.PrintStudentTicket(ticket.ShowName,ticket.Price,ticket.SchoolName);
            
        }
    }
}
