using Cinema.Infrastructure.Models;
using Cinema.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.REST.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MoviesController : ControllerBase
{
    private readonly ICrudServiceAsync<Movie> _service;

    public MoviesController(ICrudServiceAsync<Movie> service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.ReadAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var movie = await _service.ReadAsync(id);
        return movie == null ? NotFound() : Ok(movie);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Movie movie)
    {
        await _service.CreateAsync(movie);
        return CreatedAtAction(nameof(Get), new { id = movie.Id }, movie);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Movie movie)
    {
        if (id != movie.Id) return BadRequest();
        await _service.UpdateAsync(movie);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var movie = await _service.ReadAsync(id);
        if (movie == null) return NotFound();

        await _service.DeleteAsync(movie);
        return NoContent();
    }
}
