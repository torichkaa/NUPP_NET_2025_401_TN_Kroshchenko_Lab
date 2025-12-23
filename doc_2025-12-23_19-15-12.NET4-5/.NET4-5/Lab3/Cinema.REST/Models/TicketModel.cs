namespace Cinema.REST.Models;

public class TicketModel
{
    public int Id { get; set; }
    public decimal Price { get; set; }
    public int MovieId { get; set; }
}
