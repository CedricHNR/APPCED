namespace BeerApp.Web.Services;

using BeerApp.Web.DTOs;

/// <summary>
/// Service interface for managing user favorite beers.
/// Defines methods for retrieving, creating, updating, and deleting favorite beer entries.
/// All operations are user-scoped to ensure data isolation and security.
/// </summary>
public interface IFavoriteService
{
    /// <summary>
    /// Retrieves all favorite beers for a specific user.
    /// Results are ordered by creation date (most recent first).
    /// Includes full beer details including brewery, style, and country information.
    /// </summary>
    /// <param name="userId">The ID of the user whose favorites to retrieve.</param>
    /// <returns>A list of FavoriteBeerDto objects representing the user's favorite beers.</returns>
    Task<List<FavoriteBeerDto>> GetUserFavoritesAsync(string userId);

    /// <summary>
    /// Retrieves a specific favorite beer entry for a user.
    /// Verifies that the favorite belongs to the requesting user for security.
    /// </summary>
    /// <param name="favoriteId">The ID of the favorite entry to retrieve.</param>
    /// <param name="userId">The ID of the user who owns the favorite.</param>
    /// <returns>A FavoriteBeerDto if found, or null if the favorite doesn't exist or doesn't belong to the user.</returns>
    Task<FavoriteBeerDto?> GetFavoriteAsync(int favoriteId, string userId);

    /// <summary>
    /// Adds a new beer to the user's favorites with optional initial rating and comment.
    /// Prevents duplicate favorites by checking if the beer is already favorited by the user.
    /// </summary>
    /// <param name="userId">The ID of the user adding the favorite.</param>
    /// <param name="dto">The CreateFavoriteBeerDto containing the beer ID and optional rating/comment.</param>
    /// <returns>The created FavoriteBeerDto with complete beer information.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the beer is already a favorite for this user.</exception>
    /// <exception cref="KeyNotFoundException">Thrown if the specified beer ID doesn't exist.</exception>
    Task<FavoriteBeerDto> AddFavoriteAsync(string userId, CreateFavoriteBeerDto dto);

    /// <summary>
    /// Updates the user's rating and/or comment for a favorite beer.
    /// Only updates the rating and comment; the favorite itself cannot be changed.
    /// </summary>
    /// <param name="favoriteId">The ID of the favorite entry to update.</param>
    /// <param name="userId">The ID of the user who owns the favorite (for authorization).</param>
    /// <param name="dto">The UpdateFavoriteBeerDto containing the new rating and/or comment.</param>
    /// <exception cref="KeyNotFoundException">Thrown if the favorite doesn't exist or doesn't belong to the user.</exception>
    Task UpdateFavoriteAsync(int favoriteId, string userId, UpdateFavoriteBeerDto dto);

    /// <summary>
    /// Removes a beer from the user's favorites.
    /// Requires that the favorite belongs to the user for security verification.
    /// </summary>
    /// <param name="favoriteId">The ID of the favorite entry to delete.</param>
    /// <param name="userId">The ID of the user who owns the favorite (for authorization).</param>
    /// <exception cref="KeyNotFoundException">Thrown if the favorite doesn't exist or doesn't belong to the user.</exception>
    Task DeleteFavoriteAsync(int favoriteId, string userId);

    /// <summary>
    /// Determines whether a specific beer is in the user's favorites.
    /// Used for displaying favorite indicators in the UI and preventing duplicate favorites.
    /// </summary>
    /// <param name="beerId">The ID of the beer to check.</param>
    /// <param name="userId">The ID of the user to check favorites for.</param>
    /// <returns>True if the beer is in the user's favorites; false otherwise.</returns>
    Task<bool> IsBeerFavoriteAsync(int beerId, string userId);
}
