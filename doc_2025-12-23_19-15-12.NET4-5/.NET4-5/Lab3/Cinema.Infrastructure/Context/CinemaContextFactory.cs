using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Cinema.Infrastructure.Context;

public class CinemaContextFactory : IDesignTimeDbContextFactory<CinemaContext>
{
    public CinemaContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<CinemaContext>();
        optionsBuilder.UseSqlite("Data Source=cinema.db"); // те саме, що у Program.cs

        return new CinemaContext(optionsBuilder.Options);
    }
}
