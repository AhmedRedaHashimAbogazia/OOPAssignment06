using Solution;
using Solution.Cinema;

#region Part 01 : Theoretical Questions
/* Q1: What is abstraction in OOP? 
    - Abstraction is the process of exposing only what the user needs and hiding how it is implemented.
How is it different from encapsulation? 
    - Abstraction decides WHAT to show — Encapsulation decides HOW to protect what's hidden.
Give a real-world example (not from the session) that shows the difference between the two.
    - TV remote: I USE power Button but do not know how it is working
*/

/* Q2: What is the difference between an abstract class and an interface? 
    - Interface: Defines roles & capabilities
    - Abstract Class: Defines identity & shared behavior
Give at least four differences. 
    1) Multiple inheritance needed (Interface)
    2) Shared implementation required (abstract class)
    3) Represents a capability (Interface)
    4) Represents an "is-a" hierarchy (abstract class)
When would you choose one over the other?
    - The real question is not "Which one should I use?" but "What problem am I solving?"
*/

/* Q3 : Look at the following code and answer the questions below:
a) Can you write: Appliance a = new Appliance("LG"); ? 
    - NO
Why or why not?
    - Abstract classes cannot be instantiated
b) What is the difference between the three methods: PowerConsumption(), Status(), and Label()? 
Why did the designer make each one abstract, virtual, or concrete?
    1) PowerConsumption() => Abstract Method.
        - because every appliance has a different power consumption.
    2) Status() => virtual method.
        - because most appliances can use the default "Standby" status, but somedon not need.
    3) Label() => Concrete Method.
        - because the logic for creating the label is the same for all appliances
c) If you call Status() on a Toaster object, what will it return? 
    - Standby
Why?
    - Toaster does not override the Status() method
*/

/* Q4 : Look at the following code and answer the questions below:
a) What is a partial class? 
    - A partial class allows you to split a single class definition across multiple files — the compiler merges them into one class.
Why would a developer split Calculator into two files?
    - Organize large classes - Team collaboration - Enable code generation - Protect manual code

b) What is a partial method?
    - A partial method is declared in one part of a partial class and optionally implemented in another part.
What happens if the OnCalculated() implementation in Calculator.Logging.cs is deleted — will the code still compile? 
    - still compiles

c) What is an extension method? 
    - An extension method lets you add new methods to an existing type without modifying its source code, without inheritance, and without recompiling.
What are the three rules for writing one?
    - static class - static method - this on 1st Param
d) What will the following code print?
    Calculator calc = new Calculator();
    double result = calc.Add(19.5, 0.5);
    Console.WriteLine(result.ToCurrency());
    - Log: result = 20
    - $20.00
*/
#endregion

#region Part 02 : Practical (Extending the Movie Ticket Booking System)
Console.WriteLine("=== Cinema Opened ===");
Cinema cinema = new("Galaxy");
cinema.OpenCinema();

// b. Create one of each ticket type with hardcoded data. Book all three.
StandardTicket standard = new("Inception", 80m, "A5");
VIPTicket vip = new("Avengers", 200m, true);
IMAXTicket imax = new("Dune", 100m, true);
standard.Book();
vip.Book();
imax.Book();

// c. Add all three tickets to a Cinema and print them all.
cinema.AddTicket(standard);
cinema.AddTicket(vip);
cinema.AddTicket(imax);
Console.WriteLine("\n--- All Tickets (from Cinema.Reporting) ---");
cinema.PrintAllTickets();

// d. Polymorphism
Console.WriteLine("\n--- Polymorphism: Final Price per Ticket ---");
Ticket[] tickets = [standard, vip, imax];
foreach (Ticket ticket in tickets)
{
    Console.WriteLine($"{ticket.GetType().Name} => Final Price: {ticket.CalculateFinalPrice():F2}");
}

// e. Extension method: Receipt
Console.WriteLine("\n--- Extension Method: Receipt ---");
Console.WriteLine(vip.GetReceipt());

// f. Extension method: Total Revenue
Console.WriteLine("\n--- Extension Method: Total Revenue ---");
Console.WriteLine($"Total Revenue: {tickets.TotalRevenue():F2}");

// g. Close the Cinema
cinema.CloseCinema();
Console.WriteLine("=== Cinema Closed ===");
#endregion