namespace Solution;

public enum TicketTypes
{
    Standard,
    VIP,
    IMAX
}

public class SeatLocation
{
    public char Row { get; set; }
    public int Number { get; set; }
}

public static class BookingHelper
{
    private static int bookingCounter = 0;
    public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
    {
        double total = numberOfTickets * pricePerTicket;
        if (numberOfTickets >= 5)
            total *= 0.9; // 10% discount
        return total;
    }
    public static string GenerateBookingReference()
    {
        bookingCounter++;
        return $"BK-{bookingCounter}";
    }
    public static void PrintAll(IPrintable[] items)
    {
        foreach (IPrintable item in items) item?.Print();
    }
}

public abstract class Ticket : IPrintable, IBookable, ICopyable
{
    private string movieName = string.Empty;
    private decimal price;
    private static int ticketCounter;
    public int TicketId { get; }
    public abstract decimal FinalPrice { get; }
    public string MovieName
    {
        get => movieName;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                movieName = value;
        }
    }
    public decimal Price
    {
        get => price;
        set
        {
            if (value > 0)
                price = value;
        }
    }
    public Ticket(string movieName, decimal price)
    {
        MovieName = movieName;
        Price = price;
        TicketId = ++ticketCounter;
    }
    public decimal PriceAfterTax => price * 1.14m;
    public override string ToString()
    {
        return $"Ticket ID: {TicketId}, " +
               $"Movie: {MovieName}, " +
               $"Price: {Price}, " +
               $"Price After Tax: {PriceAfterTax}";
    }
    public static int GetTotalTickets()
    {
        return ticketCounter;
    }
    public void SetPrice(decimal newPrice)
    {
        Console.WriteLine($"Setting price directly: {newPrice}");
        Price = newPrice;
    }
    public void SetPrice(decimal basePrice, decimal multiplier)
    {
        decimal result = basePrice * multiplier;
        Console.WriteLine($"Setting price with multiplier: {basePrice} x {multiplier} = {result}");
        Price = result;
    }
    public virtual void Print()
       => Console.WriteLine($"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax:F2} EGP | Status: {(IsBooked ? "Booked" : "Available")}");

    public bool IsBooked { get; private set; }
    public abstract decimal CalculateFinalPrice();
    public bool Book()
    {
        if (IsBooked)
            return false;
        IsBooked = true;
        return true;
    }
    public bool Cancel()
    {
        if (!IsBooked)
            return false;
        IsBooked = false;
        return true;
    }

    public abstract Ticket Clone();
}

public class StandardTicket(string movieName, decimal price, string seatNumber) : Ticket(movieName, price)
{
    public override decimal FinalPrice => Price;
    public string SeatNumber { get; set; } = seatNumber;

    public override string ToString()
    {
        return base.ToString() +
               $"Seat Number: {SeatNumber}";
    }
    public override void Print()
    {
        base.Print();
        Console.WriteLine($"Seat: {SeatNumber}");
    }
    public override Ticket Clone()
    {
        return new StandardTicket(
            MovieName,
            Price,
            SeatNumber);
    }
    public override decimal CalculateFinalPrice()
    {
        return PriceAfterTax;
    }
}

public class VIPTicket(string movieName, decimal price, bool loungeAccess) : Ticket(movieName, price + 50m)
{
    public override decimal FinalPrice => Price;
    public bool LoungeAccess { get; set; } = loungeAccess;
    public decimal ServiceFee { get; } = 50m;
    public override string ToString()
    {
        return base.ToString() +
               $", Lounge Access: {LoungeAccess}" +
               $", Service Fee: {ServiceFee}";
    }
    public override void Print()
    {
        base.Print();
        Console.WriteLine($"Lounge: {(LoungeAccess ? "Yes" : "No")} | Service Fee: {ServiceFee} EGP");
    }
    public override Ticket Clone()
    {
        return new VIPTicket(
            MovieName,
            Price - ServiceFee,
            LoungeAccess);
    }


    public override decimal CalculateFinalPrice()
    {
        return PriceAfterTax;
    }
}

public class IMAXTicket(string movieName, decimal price, bool is3D) : Ticket(movieName, is3D ? price + 30m : price)
{
    public override decimal FinalPrice => Price;
    public bool Is3D { get; set; } = is3D;
    public override void Print()
    {
        base.Print();
        Console.WriteLine($"IMAX 3D: {(Is3D ? "Yes" : "No")}");
    }
    public override Ticket Clone()
    {
        return new IMAXTicket(
            MovieName,
            Is3D ? Price - 30m : Price,
            Is3D);
    }
    public override decimal CalculateFinalPrice()
    {
        return PriceAfterTax;
    }
}

class Projector()
{
    public bool IsOn { get; private set; }
    public void Start()
    {
        IsOn = true;
        Console.WriteLine("Projector started.");
    }
    public void Stop()
    {
        IsOn = false;
        Console.WriteLine("Projector stopped.");
    }
}

