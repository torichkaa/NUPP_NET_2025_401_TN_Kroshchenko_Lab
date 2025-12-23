using Cinema.Infrastructure.Models;
using Cinema.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.REST.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ICrudServiceAsync<Ticket> _ticketService;

    public TicketsController(ICrudServiceAsync<Ticket> ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _ticketService.ReadAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var ticket = (await _ticketService.ReadAllAsync()).FirstOrDefault(t => t.Id == id);
        return ticket != null ? Ok(ticket) : NotFound();
    }

    [HttpPost]
    [Authorize(Roles = "User,Librarian,Admin")]
    public async Task<IActionResult> Create([FromBody] Ticket ticket)
    {
        await _ticketService.CreateAsync(ticket);
        return CreatedAtAction(nameof(Get), new { id = ticket.Id }, ticket);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Librarian,Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] Ticket ticket)
    {
        ticket.Id = id;
        await _ticketService.UpdateAsync(ticket);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var ticket = (await _ticketService.ReadAllAsync()).FirstOrDefault(t => t.Id == id);
        if (ticket == null) return NotFound();
        await _ticketService.RemoveAsync(ticket);
        return NoContent();
    }
}
