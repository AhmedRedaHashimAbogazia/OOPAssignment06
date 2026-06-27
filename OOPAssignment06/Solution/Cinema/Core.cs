namespace Solution.Cinema;

public partial class Cinema(string cinemaName)
{
    public string CinemaName { get; set; } = cinemaName;

    private readonly Projector projector = new();
    private readonly Ticket[] tickets = new Ticket[20];

    public void OpenCinema()
    {
        Console.WriteLine("========== Cinema Opened ==========");
        projector.Start();
    }

    public void CloseCinema()
    {
        Console.WriteLine();
        Console.WriteLine("========== Cinema Closed ==========");
        projector.Stop();
    }
}