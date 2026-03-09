namespace BeerApp.Tests.Services;

public class FavoriteServiceTests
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
        var country = new Country { Id = 1, Name = "Belgium", Code = "BE" };
        var style = new Style { Id = 1, Name = "IPA", Description = "India Pale Ale" };
        var brewery = new Brewery { Id = 1, Name = "Test Brewery", CountryId = 1, Country = country };
        var beer = new Beer
        {
            Id = 1,
            Name = "Test Beer",
            BreweryId = 1,
            StyleId = 1,
            ABV = 5.5m,
            IBU = 40,
            Description = "A test beer",
            Brewery = brewery,
            Style = style
        };

        context.Countries.Add(country);
        context.Styles.Add(style);
        context.Breweries.Add(brewery);
        context.Beers.Add(beer);
        context.SaveChanges();
    }

    [Fact]
    public async Task AddFavoriteAsync_ShouldCreateNewFavorite()
    {
        var context = GetInMemoryDb();
        SeedTestData(context);

        var service = new FavoriteService(context);
        var userId = "user1";
        var dto = new CreateFavoriteBeerDto { BeerId = 1, PersonalRating = 4, PersonalComment = "Great beer!" };

        var result = await service.AddFavoriteAsync(userId, dto);

        Assert.NotNull(result);
        Assert.Equal(1, result.BeerId);
        Assert.Equal("Test Beer", result.BeerName);
        Assert.Equal(4, result.PersonalRating);
        Assert.Equal("Great beer!", result.PersonalComment);
    }

    [Fact]
    public async Task AddFavoriteAsync_ShouldThrowOnDuplicate()
    {
        var context = GetInMemoryDb();
        SeedTestData(context);

        var service = new FavoriteService(context);
        var userId = "user1";
        var dto = new CreateFavoriteBeerDto { BeerId = 1 };

        await service.AddFavoriteAsync(userId, dto);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.AddFavoriteAsync(userId, dto));
    }

    [Fact]
    public async Task AddFavoriteAsync_ShouldThrowOnInvalidBeer()
    {
        var context = GetInMemoryDb();
        SeedTestData(context);

        var service = new FavoriteService(context);
        var userId = "user1";
        var dto = new CreateFavoriteBeerDto { BeerId = 999 };

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.AddFavoriteAsync(userId, dto));
    }

    [Fact]
    public async Task GetUserFavoritesAsync_ShouldReturnUserFavorites()
    {
        var context = GetInMemoryDb();
        SeedTestData(context);

        var userId = "user1";
        var favorite = new FavoriteBeer
        {
            UserId = userId,
            BeerId = 1,
            PersonalRating = 5,
            PersonalComment = "Excellent!"
        };

        context.FavoriteBeers.Add(favorite);
        await context.SaveChangesAsync();

        var service = new FavoriteService(context);
        var result = await service.GetUserFavoritesAsync(userId);

        Assert.Single(result);
        Assert.Equal("Test Beer", result[0].BeerName);
    }

    [Fact]
    public async Task GetUserFavoritesAsync_ShouldNotReturnOtherUsersFavorites()
    {
        var context = GetInMemoryDb();
        SeedTestData(context);

        var favorite = new FavoriteBeer { UserId = "user1", BeerId = 1 };
        context.FavoriteBeers.Add(favorite);
        await context.SaveChangesAsync();

        var service = new FavoriteService(context);
        var result = await service.GetUserFavoritesAsync("user2");

        Assert.Empty(result);
    }

    [Fact]
    public async Task UpdateFavoriteAsync_ShouldUpdatePersonalData()
    {
        var context = GetInMemoryDb();
        SeedTestData(context);

        var userId = "user1";
        var favorite = new FavoriteBeer { UserId = userId, BeerId = 1, PersonalRating = 3 };
        context.FavoriteBeers.Add(favorite);
        await context.SaveChangesAsync();

        var service = new FavoriteService(context);
        var dto = new UpdateFavoriteBeerDto { PersonalRating = 5, PersonalComment = "Amazing!" };

        await service.UpdateFavoriteAsync(favorite.Id, userId, dto);

        var updated = await context.FavoriteBeers.FirstOrDefaultAsync(f => f.Id == favorite.Id);
        Assert.NotNull(updated);
        Assert.Equal(5, updated.PersonalRating);
        Assert.Equal("Amazing!", updated.PersonalComment);
    }

    [Fact]
    public async Task UpdateFavoriteAsync_ShouldThrowIfNotOwner()
    {
        var context = GetInMemoryDb();
        SeedTestData(context);

        var favorite = new FavoriteBeer { UserId = "user1", BeerId = 1 };
        context.FavoriteBeers.Add(favorite);
        await context.SaveChangesAsync();

        var service = new FavoriteService(context);
        var dto = new UpdateFavoriteBeerDto { PersonalRating = 5 };

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.UpdateFavoriteAsync(favorite.Id, "user2", dto));
    }

    [Fact]
    public async Task DeleteFavoriteAsync_ShouldRemoveFavorite()
    {
        var context = GetInMemoryDb();
        SeedTestData(context);

        var userId = "user1";
        var favorite = new FavoriteBeer { UserId = userId, BeerId = 1 };
        context.FavoriteBeers.Add(favorite);
        await context.SaveChangesAsync();

        var service = new FavoriteService(context);
        await service.DeleteFavoriteAsync(favorite.Id, userId);

        var result = await context.FavoriteBeers.FirstOrDefaultAsync(f => f.Id == favorite.Id);
        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteFavoriteAsync_ShouldThrowIfNotOwner()
    {
        var context = GetInMemoryDb();
        SeedTestData(context);

        var favorite = new FavoriteBeer { UserId = "user1", BeerId = 1 };
        context.FavoriteBeers.Add(favorite);
        await context.SaveChangesAsync();

        var service = new FavoriteService(context);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.DeleteFavoriteAsync(favorite.Id, "user2"));
    }

    [Fact]
    public async Task IsBeerFavoriteAsync_ShouldReturnTrueIfFavorite()
    {
        var context = GetInMemoryDb();
        SeedTestData(context);

        var userId = "user1";
        var favorite = new FavoriteBeer { UserId = userId, BeerId = 1 };
        context.FavoriteBeers.Add(favorite);
        await context.SaveChangesAsync();

        var service = new FavoriteService(context);
        var result = await service.IsBeerFavoriteAsync(1, userId);

        Assert.True(result);
    }

    [Fact]
    public async Task IsBeerFavoriteAsync_ShouldReturnFalseIfNotFavorite()
    {
        var context = GetInMemoryDb();
        SeedTestData(context);

        var service = new FavoriteService(context);
        var result = await service.IsBeerFavoriteAsync(1, "user1");

        Assert.False(result);
    }
}
