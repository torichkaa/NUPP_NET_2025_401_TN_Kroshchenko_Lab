using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Cinema.Common;

namespace Cinema.ConsoleApp;

internal static class Program
{
    // AutoResetEvent приклад (п.4): синхронізація старту другої частини роботи.
    private static readonly AutoResetEvent _readyEvent = new(false);

    public static async Task Main()
    {
        // Файли для серіалізації (додаткове завдання + п.1)
        string dataDir = Path.Combine(AppContext.BaseDirectory, "data");
        string moviesPath = Path.Combine(dataDir, "movies.json");
        string ticketsPath = Path.Combine(dataDir, "tickets.json");

        var movieCrud = new CrudServiceAsync<Movie>(moviesPath);
        var ticketCrud = new CrudServiceAsync<Ticket>(ticketsPath);

        // Показуємо, що LoadAsync працює (додаткове завдання)
        await movieCrud.LoadAsync();
        await ticketCrud.LoadAsync();

        // === 2. Створення об'єктів (CreateNew) ===
        Console.WriteLine("Додаємо фільми паралельно...");

        // Semaphore приклад (п.4): обмежимо кількість одночасних потоків
        using var semaphore = new SemaphoreSlim(initialCount: 8);

        var createTasks = new List<Task>();
        for (int i = 0; i < 2000; i++)
        {
            await semaphore.WaitAsync();
            createTasks.Add(Task.Run(async () =>
            {
                try
                {
                    Movie m = (i % 2 == 0) ? ActionMovie.CreateNew() : DramaMovie.CreateNew();
                    await movieCrud.CreateAsync(m);
                }
                finally
                {
                    semaphore.Release();
                }
            }));
        }
        await Task.WhenAll(createTasks);

        Console.WriteLine("Додаємо квитки...");
        for (int i = 0; i < 1000; i++)
        {
            await ticketCrud.CreateAsync(Ticket.CreateNew());
        }

        // Сигналізуємо, що можна продовжувати
        _readyEvent.Set();

        // Чекаємо сигнал (демо AutoResetEvent)
        _readyEvent.WaitOne();

        // === 3. LINQ: Min/Max/Avg ===
        var allMovies = (await movieCrud.ReadAllAsync()).ToList();
        var (minDur, maxDur, avgDur) = CinemaStatistics.DurationStats(allMovies);

        Console.WriteLine();
        Console.WriteLine($"Фільмів у CRUD: {allMovies.Count}");
        Console.WriteLine($"Duration: min={minDur}, max={maxDur}, avg={avgDur:F2}");

        var allTickets = (await ticketCrud.ReadAllAsync()).ToList();
        var (minPrice, maxPrice, avgPrice) = CinemaStatistics.TicketPriceStats(allTickets);

        Console.WriteLine($"Квитків у CRUD: {allTickets.Count}");
        Console.WriteLine($"Price: min={minPrice}, max={maxPrice}, avg={avgPrice:F2}");

        // === 1. Пагінація (п.1) ===
        Console.WriteLine();
        Console.WriteLine("Перші 5 фільмів (page=1, amount=5):");
        foreach (var m in await movieCrud.ReadAllAsync(page: 1, amount: 5))
            Console.WriteLine($"- {m.Title} ({m.GetGenre()})");

        // === Events (демо, не обов'язково для ЛР2, але корисно) ===
        var ticketSales = new TicketSalesService();
        ticketSales.TicketSold += (_, e) =>
        {
            Console.WriteLine();
            Console.WriteLine($"[EVENT] Продано квиток {e.Ticket.SerialNumber} (Id={e.Ticket.Id})");
            Console.WriteLine($"Ціна: {e.Ticket.Price}");
            Console.WriteLine($"Всього продано: {ticketSales.TotalSold}");
        };
        ticketSales.SellTicket(Ticket.CreateNew());

        // === 1. SaveAsync (п.1) ===
        await movieCrud.SaveAsync();
        await ticketCrud.SaveAsync();

        Console.WriteLine();
        Console.WriteLine($"Дані збережено у: {dataDir}");
        Console.WriteLine("Натисни Enter для виходу...");
        Console.ReadLine();
    }
}
