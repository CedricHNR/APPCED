namespace BeerApp.Web.Services;

using BeerApp.Web.Data;
using BeerApp.Web.DTOs;
using BeerApp.Web.Models;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Service for managing user favorite beers.
/// Provides business logic for favorite beer operations including retrieval, creation, updating, and deletion.
/// Ensures data isolation by verifying user ownership for all operations.
/// Implements the IFavoriteService interface.
/// </summary>
public class FavoriteService : IFavoriteService
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the FavoriteService class.
    /// </summary>
    /// <param name="context">The Entity Framework Core database context for database access.</param>
    public FavoriteService(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieves all favorite beers for a specific user with complete beer information.
    /// Eagerly loads all related entities to avoid N+1 query problems.
    /// Results are ordered by most recently added favorites first.
    /// </summary>
    /// <param name="userId">The ID of the user whose favorites to retrieve.</param>
    /// <returns>A list of FavoriteBeerDto objects, or an empty list if the user has no favorites.</returns>
    public async Task<List<FavoriteBeerDto>> GetUserFavoritesAsync(string userId)
    {
        // Fetch all favorites for the user with eager loading of related entities
        var favorites = await _context.FavoriteBeers
            .Where(f => f.UserId == userId)  // Filter to only this user's favorites
            .Include(f => f.Beer)
                .ThenInclude(b => b!.Brewery)
                    .ThenInclude(br => br!.Country)  // Chain includes to avoid redundant queries
            .Include(f => f.Beer)
                .ThenInclude(b => b!.Style)
            .Select(f => new FavoriteBeerDto
            {
                Id = f.Id,
                BeerId = f.BeerId,
                BeerName = f.Beer!.Name,
                BreweryName = f.Beer.Brewery!.Name,
                StyleName = f.Beer.Style!.Name,
                CountryName = f.Beer.Brewery.Country!.Name,
                ABV = f.Beer.ABV,
                IBU = f.Beer.IBU,
                Description = f.Beer.Description,
                ImageUrl = f.Beer.ImageUrl,
                PersonalRating = f.PersonalRating,
                PersonalComment = f.PersonalComment,
                CreatedAt = f.CreatedAt,
                UpdatedAt = f.UpdatedAt
            })
            .OrderByDescending(f => f.CreatedAt)  // Most recent favorites first
            .ToListAsync();

        return favorites;
    }

    /// <summary>
    /// Retrieves a specific favorite beer entry for a user.
    /// Ensures authorization by verifying the favorite belongs to the requesting user.
    /// </summary>
    /// <param name="favoriteId">The ID of the favorite entry to retrieve.</param>
    /// <param name="userId">The ID of the user who should own the favorite.</param>
    /// <returns>A FavoriteBeerDto if found and owned by the user; null otherwise.</returns>
    public async Task<FavoriteBeerDto?> GetFavoriteAsync(int favoriteId, string userId)
    {
        // Fetch the favorite with both ID and user ownership verification
        var favorite = await _context.FavoriteBeers
            .Where(f => f.Id == favoriteId && f.UserId == userId)  // Authorization check
            .Include(f => f.Beer)
                .ThenInclude(b => b!.Brewery)
                    .ThenInclude(br => br!.Country)
            .Include(f => f.Beer)
                .ThenInclude(b => b!.Style)
            .Select(f => new FavoriteBeerDto
            {
                Id = f.Id,
                BeerId = f.BeerId,
                BeerName = f.Beer!.Name,
                BreweryName = f.Beer.Brewery!.Name,
                StyleName = f.Beer.Style!.Name,
                CountryName = f.Beer.Brewery.Country!.Name,
                ABV = f.Beer.ABV,
                IBU = f.Beer.IBU,
                Description = f.Beer.Description,
                ImageUrl = f.Beer.ImageUrl,
                PersonalRating = f.PersonalRating,
                PersonalComment = f.PersonalComment,
                CreatedAt = f.CreatedAt,
                UpdatedAt = f.UpdatedAt
            })
            .FirstOrDefaultAsync();

        return favorite;
    }

    /// <summary>
    /// Adds a new favorite beer for the user.
    /// Validates that the beer exists and is not already marked as favorite by this user.
    /// Sets the creation timestamp automatically.
    /// </summary>
    /// <param name="userId">The ID of the user adding the favorite.</param>
    /// <param name="dto">The CreateFavoriteBeerDto containing beer ID and optional rating/comment.</param>
    /// <returns>The created FavoriteBeerDto with complete beer information.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the beer is already in the user's favorites.</exception>
    /// <exception cref="KeyNotFoundException">Thrown if the specified beer doesn't exist.</exception>
    public async Task<FavoriteBeerDto> AddFavoriteAsync(string userId, CreateFavoriteBeerDto dto)
    {
        // Check if this beer is already favorited by this user to prevent duplicates
        var existingFavorite = await _context.FavoriteBeers
            .FirstOrDefaultAsync(f => f.UserId == userId && f.BeerId == dto.BeerId);

        if (existingFavorite is not null)
            throw new InvalidOperationException($"Beer {dto.BeerId} is already a favorite for this user.");

        // Verify the beer exists before creating the favorite
        var beer = await _context.Beers
            .Include(b => b.Brewery)
                .ThenInclude(br => br!.Country)
            .Include(b => b.Style)
            .FirstOrDefaultAsync(b => b.Id == dto.BeerId);

        if (beer is null)
            throw new KeyNotFoundException($"Beer with ID {dto.BeerId} not found.");

        // Create the new favorite entry with the current UTC timestamp
        var favorite = new FavoriteBeer
        {
            UserId = userId,
            BeerId = dto.BeerId,
            PersonalRating = dto.PersonalRating,
            PersonalComment = dto.PersonalComment,
            CreatedAt = DateTime.UtcNow  // Set creation timestamp
        };

        // Persist the new favorite to the database
        _context.FavoriteBeers.Add(favorite);
        await _context.SaveChangesAsync();

        // Return the created favorite with complete beer information
        return new FavoriteBeerDto
        {
            Id = favorite.Id,
            BeerId = favorite.BeerId,
            BeerName = beer.Name,
            BreweryName = beer.Brewery!.Name,
            StyleName = beer.Style!.Name,
            CountryName = beer.Brewery.Country!.Name,
            ABV = beer.ABV,
            IBU = beer.IBU,
            Description = beer.Description,
            ImageUrl = beer.ImageUrl,
            PersonalRating = favorite.PersonalRating,
            PersonalComment = favorite.PersonalComment,
            CreatedAt = favorite.CreatedAt,
            UpdatedAt = favorite.UpdatedAt
        };
    }

    /// <summary>
    /// Updates the user's rating and comment for a favorite beer.
    /// Verifies user ownership before allowing the update.
    /// Sets the UpdatedAt timestamp to the current UTC time.
    /// </summary>
    /// <param name="favoriteId">The ID of the favorite entry to update.</param>
    /// <param name="userId">The ID of the user (for authorization verification).</param>
    /// <param name="dto">The UpdateFavoriteBeerDto containing new rating and comment.</param>
    /// <exception cref="KeyNotFoundException">Thrown if the favorite doesn't exist or doesn't belong to the user.</exception>
    public async Task UpdateFavoriteAsync(int favoriteId, string userId, UpdateFavoriteBeerDto dto)
    {
        // Fetch the favorite with authorization check (user ownership)
        var favorite = await _context.FavoriteBeers
            .FirstOrDefaultAsync(f => f.Id == favoriteId && f.UserId == userId);

        if (favorite is null)
            throw new KeyNotFoundException($"Favorite with ID {favoriteId} not found for this user.");

        // Update only the mutable properties (rating and comment)
        favorite.PersonalRating = dto.PersonalRating;
        favorite.PersonalComment = dto.PersonalComment;
        favorite.UpdatedAt = DateTime.UtcNow;  // Record the update time

        // Persist the changes
        _context.FavoriteBeers.Update(favorite);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Removes a beer from the user's favorites.
    /// Verifies user ownership to prevent unauthorized deletion.
    /// </summary>
    /// <param name="favoriteId">The ID of the favorite entry to delete.</param>
    /// <param name="userId">The ID of the user (for authorization verification).</param>
    /// <exception cref="KeyNotFoundException">Thrown if the favorite doesn't exist or doesn't belong to the user.</exception>
    public async Task DeleteFavoriteAsync(int favoriteId, string userId)
    {
        // Fetch the favorite with authorization check
        var favorite = await _context.FavoriteBeers
            .FirstOrDefaultAsync(f => f.Id == favoriteId && f.UserId == userId);

        if (favorite is null)
            throw new KeyNotFoundException($"Favorite with ID {favoriteId} not found for this user.");

        // Remove the favorite from the context
        _context.FavoriteBeers.Remove(favorite);

        // Persist the deletion
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Determines whether a specific beer is in a user's favorites.
    /// Efficiently checks for existence without loading full entity data.
    /// </summary>
    /// <param name="beerId">The ID of the beer to check.</param>
    /// <param name="userId">The ID of the user to check favorites for.</param>
    /// <returns>True if the beer is in the user's favorites; false otherwise.</returns>
    public async Task<bool> IsBeerFavoriteAsync(int beerId, string userId)
    {
        // Use AnyAsync for efficient existence check without loading entity
        return await _context.FavoriteBeers
            .AnyAsync(f => f.BeerId == beerId && f.UserId == userId);
    }
}
