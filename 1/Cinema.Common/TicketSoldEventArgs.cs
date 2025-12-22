using System;

namespace Cinema.Common
{
    // дані події (EventArgs)
    public class TicketSoldEventArgs : EventArgs
    {
        public Guid TicketId { get; }
        public double Price { get; }
        public DateTime SoldAt { get; }

        // конструктор
        public TicketSoldEventArgs(Guid ticketId, double price, DateTime soldAt)
        {
            TicketId = ticketId;
            Price = price;
            SoldAt = soldAt;
        }
    }
}
