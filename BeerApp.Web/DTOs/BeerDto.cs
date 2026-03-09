namespace BeerApp.Web.DTOs;

/// <summary>
/// Data Transfer Object for beer information.
/// This DTO is used to transfer beer data between the service layer and controllers/API endpoints.
/// It includes computed properties like IsFavorite to provide a complete view of beer data from the user's perspective.
/// </summary>
public class BeerDto
{
    /// <summary>
    /// Gets or sets the unique identifier for the beer.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the name of the beer.
    /// This is a required field and typically displayed as the primary beer identifier.
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Gets or sets the brewery ID for this beer.
    /// Required for editing operations to maintain the relationship between beer and brewery.
    /// </summary>
    public int BreweryId { get; set; }

    /// <summary>
    /// Gets or sets the name of the brewery that produces this beer.
    /// This is a required field and denormalized from the Brewery entity for easier display.
    /// </summary>
    public required string BreweryName { get; set; }

    /// <summary>
    /// Gets or sets the style ID for this beer.
    /// Required for editing operations to maintain the relationship between beer and style.
    /// </summary>
    public int StyleId { get; set; }

    /// <summary>
    /// Gets or sets the name of the beer style (e.g., "IPA", "Stout").
    /// This is a required field and denormalized from the Style entity for easier display.
    /// </summary>
    public required string StyleName { get; set; }

    /// <summary>
    /// Gets or sets the country ID where the beer is produced.
    /// </summary>
    public int CountryId { get; set; }

    /// <summary>
    /// Gets or sets the name of the country where the beer is produced.
    /// This is a required field and denormalized from the Country entity for easier display and filtering.
    /// </summary>
    public required string CountryName { get; set; }

    /// <summary>
    /// Gets or sets the alcohol by volume (ABV) percentage.
    /// Represents the strength of the beer and helps users find their preferred strength range.
    /// </summary>
    public decimal ABV { get; set; }

    /// <summary>
    /// Gets or sets the International Bitterness Units (IBU) value. This is optional.
    /// Measures the bitterness from hops; higher values indicate more bitterness.
    /// </summary>
    public int? IBU { get; set; }

    /// <summary>
    /// Gets or sets the detailed description of the beer. This field is optional.
    /// Contains tasting notes, aroma profiles, and other flavor characteristics.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the URL to the beer image. This field is optional.
    /// Used for visual representation of the beer in the user interface.
    /// </summary>
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Gets or sets food pairing recommendations for this beer. This field is optional.
    /// Examples: "Cheese, Chocolate", "Seafood, Spicy Dishes"
    /// </summary>
    public string? FoodPairing { get; set; }

    /// <summary>
    /// Gets or sets the ideal serving temperature in Celsius. This field is optional.
    /// Helps users understand optimal drinking temperature for maximum flavor experience.
    /// </summary>
    public int? ServingTemperatureCelsius { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the current user has marked this beer as a favorite.
    /// This is a computed property that indicates the favorite status for the authenticated user.
    /// </summary>
    public bool IsFavorite { get; set; }
}

