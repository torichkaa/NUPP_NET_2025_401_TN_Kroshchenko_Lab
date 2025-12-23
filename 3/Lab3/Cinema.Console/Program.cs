using Microsoft.EntityFrameworkCore;
using Cinema.Infrastructure.Context;
using Cinema.Infrastructure.Models;
using Cinema.Infrastructure.Repositories;
using Cinema.Infrastructure.Services;

var options = new DbContextOptionsBuilder<CinemaContext>()
    .UseSqlite("Data Source=cinema.db")
    .Options;

using var context = new CinemaContext(options);
context.Database.EnsureCreated();

// Repository
var movieRepository = new Repository<Movie>(context);

// CRUD service
var movieService = new CrudServiceAsync<Movie>(movieRepository);

// CREATE
await movieService.CreateAsync(new Movie { Title = "Inception" });
await movieService.CreateAsync(new Movie { Title = "Interstellar" });

// READ ALL
var movies = await movieService.ReadAllAsync();
Console.WriteLine("Movies:");
foreach (var movie in movies)
{
    Console.WriteLine($"{movie.Id}: {movie.Title}");
}

// PAGINATION
var pagedMovies = await movieService.ReadAllAsync(1, 1);
Console.WriteLine("Paged:");
foreach (var movie in pagedMovies)
{
    Console.WriteLine(movie.Title);
}
