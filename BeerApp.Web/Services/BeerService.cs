namespace BeerApp.Web.Services;

using BeerApp.Web.Data;
using BeerApp.Web.DTOs;
using BeerApp.Web.Models;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Service for managing beer-related operations including CRUD operations and data retrieval.
/// This service handles all business logic interactions with beers, breweries, countries, and styles.
/// It implements the IBeerService interface and provides asynchronous methods for database operations.
/// </summary>
public class BeerService : IBeerService
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the BeerService class.
    /// </summary>
    /// <param name="context">The Entity Framework Core database context for beer-related entities.</param>
    public BeerService(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieves a paginated list of beers with optional filtering by style, country, and search term.
    /// Includes eager loading of related entities (Brewery, Style, Country) to avoid N+1 query problems.
    /// </summary>
    /// <param name="pageNumber">The page number for pagination (1-based). Defaults to 1.</param>
    /// <param name="pageSize">The number of beers per page. Defaults to 10.</param>
    /// <param name="styleId">Optional style ID filter as a string. Converted to int for filtering.</param>
    /// <param name="countryId">Optional country ID filter as a string. Converted to int for filtering.</param>
    /// <param name="searchTerm">Optional search term for filtering by beer name or description (case-insensitive).</param>
    /// <returns>A tuple with the paginated list of BeerDto and total count for pagination calculation.</returns>
    public async Task<(List<BeerDto> Beers, int TotalCount)> GetBeersAsync(
        int pageNumber = 1,
        int pageSize = 10,
        string? styleId = null,
        string? countryId = null,
        string? searchTerm = null)
    {
        // Build the base query with eager loading of related entities
        var query = _context.Beers
            .Include(b => b.Brewery)
                .ThenInclude(br => br!.Country)  // Chain Include to load Country through Brewery
            .Include(b => b.Style)
            .AsQueryable();

        // Apply style filter if provided and valid
        if (!string.IsNullOrWhiteSpace(styleId) && int.TryParse(styleId, out var style))
        {
            query = query.Where(b => b.StyleId == style);
        }

        // Apply country filter if provided and valid
        // Filter by joining through Brewery to find beers from breweries in the specified country
        if (!string.IsNullOrWhiteSpace(countryId) && int.TryParse(countryId, out var country))
        {
            query = query.Where(b => b.Brewery!.CountryId == country);
        }

        // Apply search filter if provided - searches both name and description fields
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            // ToLower() is applied to both the database value and search term for case-insensitive comparison
            query = query.Where(b => b.Name.ToLower().Contains(searchTerm.ToLower()) ||
                                     b.Description!.ToLower().Contains(searchTerm.ToLower()));
        }

        // Get the total count BEFORE pagination to support pagination UI calculation
        var totalCount = await query.CountAsync();

        // Apply pagination: skip (pageNumber - 1) * pageSize records, then take pageSize records
        var beers = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new BeerDto
            {
                Id = b.Id,
                Name = b.Name,
                BreweryId = b.BreweryId,
                BreweryName = b.Brewery!.Name,
                StyleId = b.StyleId,
                StyleName = b.Style!.Name,
                CountryId = b.Brewery.Country!.Id,
                CountryName = b.Brewery.Country.Name,
                ABV = b.ABV,
                IBU = b.IBU,
                Description = b.Description,
                ImageUrl = b.ImageUrl,
                FoodPairing = b.FoodPairing,
                ServingTemperatureCelsius = b.ServingTemperatureCelsius,
                IsFavorite = false  // Default to false; favorites are checked per-user separately
            })
            .ToListAsync();

        return (beers, totalCount);
    }

    /// <summary>
    /// Retrieves detailed information about a specific beer by its ID.
    /// Includes eager loading of related brewery, country, and style information.
    /// Can optionally check if the beer is in a specific user's favorites.
    /// </summary>
    /// <param name="id">The unique identifier of the beer to retrieve.</param>
    /// <param name="userId">Optional user ID to check favorite status. If provided, IsFavorite will be set accurately.</param>
    /// <returns>A BeerDto with complete information, or null if the beer is not found.</returns>
    public async Task<BeerDto?> GetBeerByIdAsync(int id, string? userId = null)
    {
        // Eagerly load related entities to avoid separate database calls
        var beer = await _context.Beers
            .Include(b => b.Brewery)
                .ThenInclude(br => br!.Country)
            .Include(b => b.Style)
            .FirstOrDefaultAsync(b => b.Id == id);

        // Return null if beer not found
        if (beer is null)
            return null;

        // Determine favorite status for the user (if userId is provided)
        var isFavorite = false;
        if (!string.IsNullOrWhiteSpace(userId))
        {
            // Check if this beer is in the user's favorites list
            isFavorite = await _context.FavoriteBeers
                .AnyAsync(f => f.BeerId == id && f.UserId == userId);
        }

        // Map the beer entity to a DTO with all required information
        return new BeerDto
        {
            Id = beer.Id,
            Name = beer.Name,
            BreweryId = beer.BreweryId,
            BreweryName = beer.Brewery!.Name,
            StyleId = beer.StyleId,
            StyleName = beer.Style!.Name,
            CountryId = beer.Brewery.Country!.Id,
            CountryName = beer.Brewery.Country.Name,
            ABV = beer.ABV,
            IBU = beer.IBU,
            Description = beer.Description,
            ImageUrl = beer.ImageUrl,
            FoodPairing = beer.FoodPairing,
            ServingTemperatureCelsius = beer.ServingTemperatureCelsius,
            IsFavorite = isFavorite
        };
    }

    /// <summary>
    /// Retrieves all beer styles. Note: This method uses BeerDto for the return type, which is suboptimal.
    /// Consider refactoring to return StyleDto instead.
    /// </summary>
    /// <returns>A list of BeerDto objects representing styles (minimal property population).</returns>
    public async Task<List<BeerDto>> GetStylesAsync()
    {
        var styles = await _context.Styles
            .Select(s => new BeerDto
            {
                Id = s.Id,
                Name = s.Name,
                BreweryName = "",
                StyleName = "",
                CountryName = ""
            })
            .ToListAsync();

        return styles;
    }

    /// <summary>
    /// Retrieves all countries where breweries are located.
    /// Results are typically sorted for better UX in dropdown selections.
    /// </summary>
    /// <returns>A list of CountryDto objects with country information.</returns>
    public async Task<List<CountryDto>> GetCountriesAsync()
    {
        return await _context.Countries
            .Select(c => new CountryDto(c.Id, c.Name, c.Code))
            .ToListAsync();
    }

    /// <summary>
    /// Retrieves all breweries located in a specific country.
    /// Used to populate brewery dropdown when creating/editing beers based on selected country.
    /// </summary>
    /// <param name="countryId">The ID of the country to filter breweries by.</param>
    /// <returns>A list of BreweryDto objects for the specified country.</returns>
    public async Task<List<BreweryDto>> GetBreweriesByCountryAsync(int countryId)
    {
        return await _context.Breweries
            .Where(b => b.CountryId == countryId)
            .Select(b => new BreweryDto(b.Id, b.Name, b.CountryId))
            .ToListAsync();
    }

    /// <summary>
    /// Retrieves all beer styles available in the system with full details.
    /// Used for populating style selection dropdowns in the beer creation/edit forms.
    /// </summary>
    /// <returns>A list of StyleDto objects containing complete style information.</returns>
    public async Task<List<StyleDto>> GetAllStylesAsync()
    {
        return await _context.Styles
            .Select(s => new StyleDto(s.Id, s.Name, s.Description))
            .ToListAsync();
    }

    /// <summary>
    /// Creates a new beer entry in the catalog.
    /// Automatically sets the CreatedAt timestamp to the current UTC time.
    /// </summary>
    /// <param name="beer">The Beer object with all required properties populated.</param>
    /// <returns>The created Beer object with its automatically assigned ID from the database.</returns>
    public async Task<Beer> CreateBeerAsync(Beer beer)
    {
        // Set the creation timestamp to current UTC time
        beer.CreatedAt = DateTime.UtcNow;

        // Add the beer to the change tracker
        _context.Beers.Add(beer);

        // Persist changes to the database
        await _context.SaveChangesAsync();

        return beer;
    }

    /// <summary>
    /// Updates an existing beer's information.
    /// Only updates the beer's editable properties; ID and CreatedAt remain unchanged.
    /// </summary>
    /// <param name="id">The unique identifier of the beer to update.</param>
    /// <param name="beer">The Beer object containing updated values.</param>
    /// <exception cref="KeyNotFoundException">Thrown if no beer with the specified ID is found.</exception>
    public async Task UpdateBeerAsync(int id, Beer beer)
    {
        // Retrieve the existing beer from the database
        var existingBeer = await _context.Beers.FindAsync(id);

        // Throw exception if beer not found to maintain data integrity
        if (existingBeer is null)
            throw new KeyNotFoundException($"Bière avec l'ID {id} non trouvée");

        // Update all editable properties from the provided beer object
        existingBeer.Name = beer.Name;
        existingBeer.BreweryId = beer.BreweryId;
        existingBeer.StyleId = beer.StyleId;
        existingBeer.ABV = beer.ABV;
        existingBeer.IBU = beer.IBU;
        existingBeer.Description = beer.Description;
        existingBeer.ImageUrl = beer.ImageUrl;
        existingBeer.FoodPairing = beer.FoodPairing;
        existingBeer.ServingTemperatureCelsius = beer.ServingTemperatureCelsius;

        // Mark the entity as modified (explicit update call)
        _context.Beers.Update(existingBeer);

        // Persist the changes to the database
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Deletes a beer from the catalog.
    /// Cascading delete rules in the database will also remove related FavoriteBeer entries.
    /// </summary>
    /// <param name="id">The unique identifier of the beer to delete.</param>
    /// <exception cref="KeyNotFoundException">Thrown if no beer with the specified ID is found.</exception>
    public async Task DeleteBeerAsync(int id)
    {
        // Retrieve the beer to delete
        var beer = await _context.Beers.FindAsync(id);

        // Throw exception if beer not found to prevent silent failures
        if (beer is null)
            throw new KeyNotFoundException($"Bière avec l'ID {id} non trouvée");

        // Remove the beer from the context
        _context.Beers.Remove(beer);

        // Persist the deletion to the database
        await _context.SaveChangesAsync();
    }
}
