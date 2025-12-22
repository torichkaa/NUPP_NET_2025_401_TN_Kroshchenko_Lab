using System;
using Cinema.Common;

class Program
{
    static void Main()
    {
        // --- Extension method ---
        Movie movie = new ActionMovie("Matrix", 136, 25);
        Console.WriteLine($"Фільм: {movie.Title}, довгий? {movie.IsLong()}");

        // --- CRUD Service ---
        var movieCrud = new CrudService<Movie>();
        movieCrud.Create(movie);

        Console.WriteLine("\nФільми в CRUD:");
        foreach (var m in movieCrud.ReadAll())
        {
            Console.WriteLine($"- {m.Title} ({m.GetGenre()})");
        }

        // --- Події + static ---
        var ticketService = new TicketSalesService();

        // підписка на подію
        ticketService.TicketSold += (sender, e) =>
        {
            Console.WriteLine($"\n[EVENT] Продано квиток {e.TicketId}");
            Console.WriteLine($"Ціна: {e.Price}");
            Console.WriteLine($"Всього продано: {CinemaStatistics.TotalTicketsSold}");
        };

        var ticket = new Ticket(150, "A-001");
        ticketService.Sell(ticket);

        Console.WriteLine("\nНатисни Enter для виходу...");
        Console.ReadLine();
    }
}
