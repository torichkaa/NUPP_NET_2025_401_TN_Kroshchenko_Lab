using System.Collections.Generic;
using System.Linq;

namespace Cinema.Common;

public static class CinemaStatistics
{
    public static (int min, int max, double avg) DurationStats(IEnumerable<Movie> movies)
    {
        var list = movies.ToList();
        if (list.Count == 0) return (0, 0, 0);

        int min = list.Min(m => m.Duration);
        int max = list.Max(m => m.Duration);
        double avg = list.Average(m => m.Duration);

        return (min, max, avg);
    }

    public static (double min, double max, double avg) TicketPriceStats(IEnumerable<Ticket> tickets)
    {
        var list = tickets.ToList();
        if (list.Count == 0) return (0, 0, 0);

        double min = list.Min(t => t.Price);
        double max = list.Max(t => t.Price);
        double avg = list.Average(t => t.Price);

        return (min, max, avg);
    }
}
