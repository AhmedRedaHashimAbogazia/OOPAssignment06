namespace Solution.Cinema;


public partial class Cinema
{
    public void PrintAllTickets()
    {
        Console.WriteLine();
        Console.WriteLine("========== All Tickets ==========");
        foreach (Ticket ticket in tickets)
            ticket?.Print();
    }
}
