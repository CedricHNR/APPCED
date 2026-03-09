namespace BeerApp.Web.Models;

/// <summary>
/// Represents a beer style classification (e.g., IPA, Stout, Lager, Wheat Beer).
/// Beer styles define characteristics like flavor profile, body, color, and alcohol content range.
/// </summary>
public class Style
{
    /// <summary>
    /// Gets or sets the unique identifier for the beer style.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the name of the beer style (e.g., "India Pale Ale", "Stout", "Pilsner").
    /// This is a required field and serves as the primary identifier from a user's perspective.
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Gets or sets a detailed description of the beer style. This field is optional.
    /// Includes information about flavor profile, origin, brewing methods, color, and typical ABV/IBU ranges.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the collection of beers that belong to this style.
    /// This is a one-to-many relationship where multiple beers can share the same style classification.
    /// </summary>
    public ICollection<Beer> Beers { get; set; } = new List<Beer>();
}
