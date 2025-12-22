using System;

namespace Cinema.Common;

public sealed class TicketSoldEventArgs : EventArgs
{
    public TicketSoldEventArgs(Ticket ticket)
    {
        Ticket = ticket;
    }

    public Ticket Ticket { get; }
}
