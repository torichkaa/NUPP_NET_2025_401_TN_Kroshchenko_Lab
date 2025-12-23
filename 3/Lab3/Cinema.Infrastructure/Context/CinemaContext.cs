using Microsoft.EntityFrameworkCore;
using Cinema.Infrastructure.Models;

namespace Cinema.Infrastructure.Context;

public class CinemaContext : DbContext
{
    public CinemaContext(DbContextOptions<CinemaContext> options)
        : base(options)
    {
    }

    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Movie>()
            .HasMany(m => m.Tickets)
            .WithOne(t => t.Movie)
            .HasForeignKey(t => t.MovieId);

        base.OnModelCreating(modelBuilder);
    }
}
