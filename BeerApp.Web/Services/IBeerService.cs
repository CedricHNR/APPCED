namespace BeerApp.Web.Services;

using BeerApp.Web.DTOs;
using BeerApp.Web.Models;

/// <summary>
/// Service interface for managing beer-related operations.
/// Defines all methods for performing CRUD operations on beers and retrieving related entities
/// like countries, breweries, and styles. All methods are asynchronous for non-blocking I/O operations.
/// </summary>
public interface IBeerService
{
    // ============================================================================
    // READ Operations - Retrieve beer and related data from the database
    // ============================================================================

    /// <summary>
    /// Retrieves a paginated list of beers with optional filtering and searching.
    /// </summary>
    /// <param name="pageNumber">The page number for pagination (1-based indexing). Defaults to 1.</param>
    /// <param name="pageSize">The number of beers per page. Defaults to 10.</param>
    /// <param name="styleId">Optional filter by beer style ID. If provided, only beers with this style are returned.</param>
    /// <param name="countryId">Optional filter by country ID. If provided, only beers from breweries in this country are returned.</param>
    /// <param name="searchTerm">Optional search term to filter beers by name or description (case-insensitive).</param>
    /// <returns>
    /// A tuple containing:
    /// - Beers: List of BeerDto objects for the requested page
    /// - TotalCount: Total number of beers matching the filters (for pagination calculation)
    /// </returns>
    Task<(List<BeerDto> Beers, int TotalCount)> GetBeersAsync(
        int pageNumber = 1,
        int pageSize = 10,
        string? styleId = null,
        string? countryId = null,
        string? searchTerm = null);

    /// <summary>
    /// Retrieves detailed information about a specific beer by its ID.
    /// </summary>
    /// <param name="id">The unique identifier of the beer to retrieve.</param>
    /// <param name="userId">Optional user ID to determine if the beer is in the user's favorites.</param>
    /// <returns>A BeerDto containing the beer's information, or null if the beer is not found.</returns>
    Task<BeerDto?> GetBeerByIdAsync(int id, string? userId = null);

    /// <summary>
    /// Retrieves all beer styles available in the system.
    /// Note: This method returns BeerDto objects but only populates minimal properties.
    /// Consider renaming or refactoring to return a more appropriate type.
    /// </summary>
    /// <returns>A list of BeerDto objects representing available beer styles.</returns>
    Task<List<BeerDto>> GetStylesAsync();

    /// <summary>
    /// Retrieves all countries where breweries are located.
    /// Used for populating country filter dropdowns and country-based search.
    /// </summary>
    /// <returns>A list of CountryDto objects containing country ID, name, and ISO code.</returns>
    Task<List<CountryDto>> GetCountriesAsync();

    /// <summary>
    /// Retrieves all breweries located in a specific country.
    /// Used for populating brewery selection when creating or editing a beer.
    /// </summary>
    /// <param name="countryId">The ID of the country to retrieve breweries for.</param>
    /// <returns>A list of BreweryDto objects for breweries in the specified country.</returns>
    Task<List<BreweryDto>> GetBreweriesByCountryAsync(int countryId);

    /// <summary>
    /// Retrieves all beer styles available in the system with full details.
    /// Used for populating style selection dropdowns when creating or editing beers.
    /// </summary>
    /// <returns>A list of StyleDto objects containing style ID, name, and description.</returns>
    Task<List<StyleDto>> GetAllStylesAsync();

    // ============================================================================
    // CREATE Operation - Add new beer to the database
    // ============================================================================

    /// <summary>
    /// Creates a new beer entry in the catalog.
    /// Sets the CreatedAt timestamp to the current UTC time.
    /// </summary>
    /// <param name="beer">The Beer object containing all required and optional beer information.</param>
    /// <returns>The created Beer object with its assigned ID from the database.</returns>
    /// <remarks>This method requires user authentication and authorization.</remarks>
    Task<Beer> CreateBeerAsync(Beer beer);

    // ============================================================================
    // UPDATE Operation - Modify existing beer in the database
    // ============================================================================

    /// <summary>
    /// Updates an existing beer's information.
    /// All beer properties except ID and CreatedAt can be modified.
    /// </summary>
    /// <param name="id">The unique identifier of the beer to update.</param>
    /// <param name="beer">The Beer object containing updated information.</param>
    /// <exception cref="KeyNotFoundException">Thrown when a beer with the specified ID is not found.</exception>
    /// <remarks>This method requires user authentication and authorization.</remarks>
    Task UpdateBeerAsync(int id, Beer beer);

    // ============================================================================
    // DELETE Operation - Remove beer from the database
    // ============================================================================

    /// <summary>
    /// Deletes a beer from the catalog.
    /// This operation cascades to delete related favorite entries.
    /// </summary>
    /// <param name="id">The unique identifier of the beer to delete.</param>
    /// <exception cref="KeyNotFoundException">Thrown when a beer with the specified ID is not found.</exception>
    /// <remarks>This method requires user authentication and authorization.</remarks>
    Task DeleteBeerAsync(int id);
}

/// <summary>
/// Data Transfer Object for country information.
/// Used for transferring country data without exposing the full Country entity.
/// </summary>
/// <param name="Id">The unique identifier for the country.</param>
/// <param name="Name">The full name of the country (e.g., "Belgium", "Germany").</param>
/// <param name="Code">The ISO 3166-1 alpha-2 country code (e.g., "BE", "DE").</param>
public record CountryDto(int Id, string Name, string Code);

/// <summary>
/// Data Transfer Object for brewery information.
/// Used for transferring brewery data without exposing the full Brewery entity.
/// </summary>
/// <param name="Id">The unique identifier for the brewery.</param>
/// <param name="Name">The name of the brewery.</param>
/// <param name="CountryId">The ID of the country where the brewery is located.</param>
public record BreweryDto(int Id, string Name, int CountryId);

/// <summary>
/// Data Transfer Object for beer style information.
/// Used for transferring style data without exposing the full Style entity.
/// </summary>
/// <param name="Id">The unique identifier for the beer style.</param>
/// <param name="Name">The name of the style (e.g., "India Pale Ale", "Stout").</param>
/// <param name="Description">Optional detailed description of the style characteristics.</param>
public record StyleDto(int Id, string Name, string? Description);
