using System;
using System.Linq;
using System.Collections.Generic;

public class Booking
{
    public string CustomerName { get; set; }
    public string Destination { get; set; }
    public double Price { get; set; }
    public int DurationInDay { get; set; }
    public bool IsInternational { get; set; }
}

class Program
{
    static void Main()
    {
        List<Booking> bookings = new List<Booking>
        {
            new Booking { CustomerName = "Aarav", Destination = "Pokhara", Price = 8000, DurationInDay = 3, IsInternational = false },
            new Booking { CustomerName = "Sita", Destination = "Dubai", Price = 45000, DurationInDay = 5, IsInternational = true },
            new Booking { CustomerName = "Karan", Destination = "Chitwan", Price = 12000, DurationInDay = 4, IsInternational = false },
            new Booking { CustomerName = "Mina", Destination = "Bangkok", Price = 38000, DurationInDay = 6, IsInternational = true },
            new Booking { CustomerName = "John", Destination = "Kathmandu", Price = 6000, DurationInDay = 2, IsInternational = false }
        };

        var expensiveTours = bookings.Where(b => b.Price > 10000);
        var longTours = bookings.Where(b => b.DurationInDay > 4);

        Console.WriteLine("Tours Above Rs. 10,000:");
        foreach (var t in expensiveTours)
            Console.WriteLine($"{t.CustomerName} → {t.Destination}, Price: {t.Price}");

        Console.WriteLine("\nTours More Than 4 Days:");
        foreach (var t in longTours)
            Console.WriteLine($"{t.CustomerName} → {t.Destination}, Duration: {t.DurationInDay} days");
    }
}
