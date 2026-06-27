namespace Solution;

public static class TicketExtensions
{
    public static string GetReceipt(this Ticket ticket)
    {
        return
            $"""
            ========== RECEIPT ==========
            Movie    : {ticket.MovieName}
            Type     : {ticket.GetType().Name}
            Price    : {ticket.Price}
            Final    : {ticket.CalculateFinalPrice():F2}
            Status   : {(ticket.IsBooked ? "Booked" : "Available")}
            =============================
            """;
    }

    public static decimal TotalRevenue(this Ticket[] tickets)
    {
        decimal total = 0;

        foreach (Ticket ticket in tickets)
        {
            if (ticket != null)
                total += ticket.CalculateFinalPrice();
        }
        return total;
    }
}
