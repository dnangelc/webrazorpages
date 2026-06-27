using Slugify;
using Microsoft.EntityFrameworkCore;

namespace Webrazorpages.Data;

public class MoviesContext : DbContext
{
    public MoviesContext()
    {
        this.Database.EnsureCreated();
    }

    public MoviesContext(DbContextOptions<MoviesContext> options) : base(options)
    {
        this.Database.EnsureCreated();
    }

    public DbSet<Movie> Movies { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var slugfy = new SlugHelper();

        string[] names = [
            "O poderoso chefao",
            "O poderoso chefao 2",
            "O poderoso chefao 3",
            "O poderoso chefao 4",
            "O poderoso chefao 5",
            "O poderoso chefao 6"
            ];
        int counter = 1;
        var movies = new List<Movie>();
        foreach (var name in names)
        {
            movies.Add(new Movie
            {
                Id = counter,
                Name = name,
                Permalink = slugfy.GenerateSlug(name)
            });
            counter++;
        }
        modelBuilder
            .Entity<Movie>()
            .HasData(movies);
    }
}
