namespace BeerApp.Web.Models;

/// <summary>
/// Represents a country where breweries are located.
/// This model enables geographical classification and filtering of beers by their origin country.
/// </summary>
public class Country
{
    /// <summary>
    /// Gets or sets the unique identifier for the country.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the full name of the country (e.g., "Belgium", "Germany").
    /// This is a required field.
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Gets or sets the ISO 3166-1 alpha-2 country code (e.g., "BE", "DE", "US").
    /// This is a required field and used for standardized country representation.
    /// </summary>
    public required string Code { get; set; }

    /// <summary>
    /// Gets or sets the collection of breweries located in this country.
    /// This is a one-to-many relationship where multiple breweries can be located in the same country.
    /// </summary>
    public ICollection<Brewery> Breweries { get; set; } = new List<Brewery>();
}
