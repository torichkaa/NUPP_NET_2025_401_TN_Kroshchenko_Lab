using System;

namespace Cinema.Common;

public sealed class ActionMovie : Movie
{
    public int StuntsCount { get; set; }

    // конструктор
    public ActionMovie(string title, int duration, int stuntsCount)
        : base(title, duration)
    {
        StuntsCount = stuntsCount;
    }

    /// <summary>
    /// Створює новий об'єкт із згенерованими даними (вимога ЛР2, п.2).
    /// </summary>
    public static ActionMovie CreateNew()
    {
        string[] titles =
        [
            "Matrix", "Mad Max", "John Wick", "Die Hard", "Terminator", "Mission: Impossible"
        ];

        var rnd = Random.Shared;
        string title = titles[rnd.Next(titles.Length)] + " #" + rnd.Next(1, 6);
        int duration = rnd.Next(85, 181);
        int stunts = rnd.Next(5, 51);

        return new ActionMovie(title, duration, stunts);
    }
}
