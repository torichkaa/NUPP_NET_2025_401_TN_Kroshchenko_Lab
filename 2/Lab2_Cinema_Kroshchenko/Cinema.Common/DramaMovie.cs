using System;

namespace Cinema.Common;

public sealed class DramaMovie : Movie
{
    public double Rating { get; set; }

    // конструктор
    public DramaMovie(string title, int duration, double rating)
        : base(title, duration)
    {
        Rating = rating;
    }

    /// <summary>
    /// Створює новий об'єкт із згенерованими даними (вимога ЛР2, п.2).
    /// </summary>
    public static DramaMovie CreateNew()
    {
        string[] titles =
        [
            "The Shawshank Redemption", "The Godfather", "Fight Club", "Forrest Gump", "Whiplash"
        ];

        var rnd = Random.Shared;
        string title = titles[rnd.Next(titles.Length)] + " (Remastered " + rnd.Next(2000, 2026) + ")";
        int duration = rnd.Next(90, 211);
        double rating = Math.Round(rnd.NextDouble() * 4 + 6, 1); // 6.0 - 10.0

        return new DramaMovie(title, duration, rating);
    }
}
