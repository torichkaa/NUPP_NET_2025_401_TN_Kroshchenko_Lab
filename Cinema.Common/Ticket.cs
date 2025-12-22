using System;

namespace Cinema.Common
{
    // окремий клас (без наслідування)
   public class Ticket : IEntity
    {
        // властивість
        public Guid Id { get; set; }

        // властивість
        public double Price { get; set; }

        // властивість
        public string SerialNumber { get; set; }

        // конструктор
        public Ticket(double price, string serialNumber)
        {
            Id = Guid.NewGuid();
            Price = price;
            SerialNumber = serialNumber;
        }
    }
}
