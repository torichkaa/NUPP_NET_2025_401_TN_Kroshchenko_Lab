using System;

namespace Cinema.Common;

/// <summary>
/// Сервіс продажу квитків, демонстрація Events (залишено з ЛР1).
/// </summary>
public sealed class TicketSalesService
{
    public event EventHandler<TicketSoldEventArgs>? TicketSold;

    public int TotalSold { get; private set; }

    public void SellTicket(Ticket ticket)
    {
        TotalSold++;
        TicketSold?.Invoke(this, new TicketSoldEventArgs(ticket));
    }
}
