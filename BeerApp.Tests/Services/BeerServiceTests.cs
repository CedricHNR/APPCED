namespace BeerApp.Tests.Services;

public class BeerServiceTests
{
    private ApplicationDbContext GetInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new ApplicationDbContext(options);
        return context;
    }

    private void SeedTestData(ApplicationDbContext context)
    {
        var belgium = new Country { Id = 1, Name = "Belgium", Code = "BE" };
        var ipas = new Style { Id = 1, Name = "IPA", Description = "India Pale Ale" };
        var stout = new Style { Id = 2, Name = "Stout", Description = "Dark Beer" };

        var brewery1 = new Brewery { Id = 1, Name = "Brewery A", CountryId = 1, Country = belgium };
        var brewery2 = new Brewery { Id = 2, Name = "Brewery B", CountryId = 1, Country = belgium };

        var beer1 = new Beer
        {
            Id = 1,
            Name = "IPA Classic",
            BreweryId = 1,
            StyleId = 1,
            ABV = 6.5m,
            IBU = 60,
            Description = "Classic IPA",
            Brewery = brewery1,
            Style = ipas
        };

        var beer2 = new Beer
        {
            Id = 2,
            Name = "Dark Stout",
            BreweryId = 2,
            StyleId = 2,
            ABV = 7.0m,
            IBU = 45,
            Description = "Dark and creamy",
            Brewery = brewery2,
            Style = stout
        };

        context.Countries.Add(belgium);
        context.Styles.AddRange(ipas, stout);
        context.Breweries.AddRange(brewery1, brewery2);
        context.Beers.AddRange(beer1, beer2);
        context.SaveChanges();
    }

    [Fact]
    public async Task GetBeersAsync_ShouldReturnPaginatedBeers()
    {
        var context = GetInMemoryDb();
        SeedTestData(context);

        var service = new BeerService(context);
        var (beers, totalCount) = await service.GetBeersAsync(pageNumber: 1, pageSize: 10);

        Assert.Equal(2, beers.Count);
        Assert.Equal(2, totalCount);
    }

    [Fact]
    public async Task GetBeersAsync_ShouldFilterByStyle()
    {
        var context = GetInMemoryDb();
        SeedTestData(context);

        var service = new BeerService(context);
        var (beers, totalCount) = await service.GetBeersAsync(styleId: "1");

        Assert.Single(beers);
        Assert.Equal("IPA Classic", beers[0].Name);
    }

    [Fact]
    public async Task GetBeersAsync_ShouldSearchByName()
    {
        var context = GetInMemoryDb();
        SeedTestData(context);

        var service = new BeerService(context);
        var (beers, totalCount) = await service.GetBeersAsync(searchTerm: "Stout");

        Assert.Single(beers);
        Assert.Equal("Dark Stout", beers[0].Name);
    }

    [Fact]
    public async Task GetBeersAsync_ShouldPaginate()
    {
        var context = GetInMemoryDb();
        SeedTestData(context);

        var service = new BeerService(context);
        var (beers, totalCount) = await service.GetBeersAsync(pageNumber: 1, pageSize: 1);

        Assert.Single(beers);
        Assert.Equal(2, totalCount);
    }

    [Fact]
    public async Task GetBeerByIdAsync_ShouldReturnBeer()
    {
        var context = GetInMemoryDb();
        SeedTestData(context);

        var service = new BeerService(context);
        var beer = await service.GetBeerByIdAsync(1);

        Assert.NotNull(beer);
        Assert.Equal("IPA Classic", beer.Name);
        Assert.Equal("Brewery A", beer.BreweryName);
    }

    [Fact]
    public async Task GetBeerByIdAsync_ShouldReturnNullForInvalidId()
    {
        var context = GetInMemoryDb();
        SeedTestData(context);

        var service = new BeerService(context);
        var beer = await service.GetBeerByIdAsync(999);

        Assert.Null(beer);
    }

    [Fact]
    public async Task GetBeerByIdAsync_ShouldSetIsFavoriteFlag()
    {
        var context = GetInMemoryDb();
        SeedTestData(context);

        var userId = "user1";
        var favorite = new FavoriteBeer { UserId = userId, BeerId = 1 };
        context.FavoriteBeers.Add(favorite);
        await context.SaveChangesAsync();

        var service = new BeerService(context);
        var beer = await service.GetBeerByIdAsync(1, userId);

        Assert.NotNull(beer);
        Assert.True(beer.IsFavorite);
    }
}
