namespace BeerApp.Web.Data;

using BeerApp.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Beer> Beers { get; set; }
    public DbSet<Brewery> Breweries { get; set; }
    public DbSet<Style> Styles { get; set; }
    public DbSet<Country> Countries { get; set; }
    public DbSet<FavoriteBeer> FavoriteBeers { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Beer>()
            .HasOne(b => b.Brewery)
            .WithMany(b => b.Beers)
            .HasForeignKey(b => b.BreweryId);

        builder.Entity<Beer>()
            .HasOne(b => b.Style)
            .WithMany(s => s.Beers)
            .HasForeignKey(b => b.StyleId);

        builder.Entity<Brewery>()
            .HasOne(b => b.Country)
            .WithMany(c => c.Breweries)
            .HasForeignKey(b => b.CountryId);

        builder.Entity<FavoriteBeer>()
            .HasOne(f => f.Beer)
            .WithMany(b => b.Favorites)
            .HasForeignKey(f => f.BeerId);

        builder.Entity<FavoriteBeer>()
            .HasIndex(f => new { f.UserId, f.BeerId })
            .IsUnique();
    }
}
