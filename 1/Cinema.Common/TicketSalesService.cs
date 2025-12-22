using System;

namespace Cinema.Common
{
    public class TicketSalesService
    {
        // делегат (тип обробника події)
        public delegate void TicketSoldHandler(object? sender, TicketSoldEventArgs e);

        // подія
        public event TicketSoldHandler? TicketSold;

        // метод: продати квиток
        public void Sell(Ticket ticket)
        {
            // статичний метод + статичне поле
            CinemaStatistics.RegisterSale();

            // підняти подію (сповістити підписників)
            TicketSold?.Invoke(this, new TicketSoldEventArgs(ticket.Id, ticket.Price, DateTime.Now));
        }
    }
}
