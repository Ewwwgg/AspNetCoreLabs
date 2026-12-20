using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using MoviesApi.Models;
namespace MoviesApi.Data;

public sealed class MovieContext(DbContextOptions<MovieContext> options) : DbContext(options)
{
    public DbSet<Movie> Movies => Set<Movie>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        var movie = builder.Entity<Movie>();
        movie.Property(x => x.Title).HasMaxLength(160).IsRequired();
        movie.Property(x => x.Genre).HasMaxLength(80).IsRequired();
        movie.Property(x => x.Rating).HasPrecision(4, 2);
        movie.HasData(new Movie { Id = 1, Title = "Захар Беркут", Genre = "Історична драма", Year = 2019, Rating = 7.20m });
    }
}

// The offline design-time connection is adequate for generating the migration only.
public sealed class MovieDesignTimeFactory : IDesignTimeDbContextFactory<MovieContext>
{
    public MovieContext CreateDbContext(string[] args) => new(new DbContextOptionsBuilder<MovieContext>()
        .UseSqlServer(Environment.GetEnvironmentVariable("ConnectionStrings__Lab") ??
            "Server=localhost;Database=MoviesLab;Integrated Security=True").Options);
}
