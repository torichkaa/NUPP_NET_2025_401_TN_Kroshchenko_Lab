using System;

namespace Cinema.Common;

public sealed class Ticket : IEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public double Price { get; set; }

    public string SerialNumber { get; set; }

    // конструктор
    public Ticket(double price, string serialNumber)
    {
        Price = price;
        SerialNumber = serialNumber;
    }

    /// <summary>
    /// Створює новий квиток із згенерованими даними (вимога ЛР2, п.2).
    /// </summary>
    public static Ticket CreateNew()
    {
        var rnd = Random.Shared;
        double price = rnd.Next(120, 401); // грн
        string serial = $"TK-{rnd.Next(100000, 999999)}";
        return new Ticket(price, serial);
    }
}
