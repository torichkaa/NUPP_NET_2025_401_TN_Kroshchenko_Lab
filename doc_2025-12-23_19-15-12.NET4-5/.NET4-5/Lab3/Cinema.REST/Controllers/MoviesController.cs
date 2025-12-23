using Cinema.Infrastructure.Models;
using Cinema.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.REST.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MoviesController : ControllerBase
{
    private readonly ICrudServiceAsync<Movie> _movieService;

    public MoviesController(ICrudServiceAsync<Movie> movieService)
    {
        _movieService = movieService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _movieService.ReadAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var movie = (await _movieService.ReadAllAsync()).FirstOrDefault(m => m.Id == id);
        return movie != null ? Ok(movie) : NotFound();
    }

    [HttpPost]
    [Authorize(Roles = "Librarian,Admin")]
    public async Task<IActionResult> Create([FromBody] Movie movie)
    {
        await _movieService.CreateAsync(movie);
        return CreatedAtAction(nameof(Get), new { id = movie.Id }, movie);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Librarian,Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] Movie movie)
    {
        movie.Id = id;
        await _movieService.UpdateAsync(movie);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var movie = (await _movieService.ReadAllAsync()).FirstOrDefault(m => m.Id == id);
        if (movie == null) return NotFound();
        await _movieService.RemoveAsync(movie);
        return NoContent();
    }
}
