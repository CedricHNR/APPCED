namespace BeerApp.Web.Models;

/// <summary>
/// Represents a beer brewery that produces beers in the catalog.
/// This model stores brewery information including location, contact details, and associated beers.
/// </summary>
public class Brewery
{
    /// <summary>
    /// Gets or sets the unique identifier for the brewery.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the name of the brewery (e.g., "Rochefort", "Guinness", "Carlsberg").
    /// This is a required field.
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Gets or sets the foreign key reference to the country where this brewery is located.
    /// </summary>
    public int CountryId { get; set; }

    /// <summary>
    /// Gets or sets the country navigation property where this brewery is located.
    /// </summary>
    public Country? Country { get; set; }

    /// <summary>
    /// Gets or sets a detailed description of the brewery. This field is optional.
    /// May include brewery history, founding date, specialties, and notable achievements.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the official website URL of the brewery. This field is optional.
    /// Allows users to visit the brewery's online presence for more information.
    /// </summary>
    public string? Website { get; set; }

    /// <summary>
    /// Gets or sets the collection of beers produced by this brewery.
    /// This is a one-to-many relationship where a brewery can produce multiple beers in the catalog.
    /// </summary>
    public ICollection<Beer> Beers { get; set; } = new List<Beer>();
}
