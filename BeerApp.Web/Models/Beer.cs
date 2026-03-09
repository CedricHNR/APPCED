namespace BeerApp.Web.Models;

/// <summary>
/// Represents a beer in the catalog.
/// This is the core domain model for managing beer information including brewery details,
/// style classification, and technical specifications.
/// </summary>
public class Beer
{
    /// <summary>
    /// Gets or sets the unique identifier for the beer.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the name of the beer. This is a required field.
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Gets or sets the foreign key reference to the brewery that produces this beer.
    /// </summary>
    public int BreweryId { get; set; }

    /// <summary>
    /// Gets or sets the brewery navigation property that produces this beer.
    /// </summary>
    public Brewery? Brewery { get; set; }

    /// <summary>
    /// Gets or sets the foreign key reference to the style of this beer.
    /// </summary>
    public int StyleId { get; set; }

    /// <summary>
    /// Gets or sets the style navigation property (e.g., IPA, Stout, Lager).
    /// </summary>
    public Style? Style { get; set; }

    /// <summary>
    /// Gets or sets the alcohol by volume (ABV) percentage.
    /// Typical range is 0-15% for most beers.
    /// </summary>
    public decimal ABV { get; set; }

    /// <summary>
    /// Gets or sets the International Bitterness Units (IBU) value.
    /// This measures the bitterness from hops. Higher values indicate more bitterness.
    /// This is an optional field as some beers (like wheat beers) may not have IBU values.
    /// </summary>
    public int? IBU { get; set; }

    /// <summary>
    /// Gets or sets the detailed description of the beer. This field is optional.
    /// Contains tasting notes, aroma profiles, and other relevant information.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the URL to the beer image. This field is optional.
    /// Used for displaying the beer's visual representation in the UI.
    /// </summary>
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Gets or sets food pairing recommendations for this beer. This field is optional.
    /// Examples: "Cheese, Chocolate", "Seafood, Light Dishes"
    /// </summary>
    public string? FoodPairing { get; set; }

    /// <summary>
    /// Gets or sets the ideal serving temperature in Celsius. This field is optional.
    /// Helps users understand the optimal drinking temperature for maximum flavor.
    /// </summary>
    public int? ServingTemperatureCelsius { get; set; }

    /// <summary>
    /// Gets or sets the creation timestamp in UTC.
    /// Defaults to the current UTC time when the beer is added to the catalog.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets the collection of user favorites that reference this beer.
    /// This is a one-to-many relationship where users can favorite this beer.
    /// </summary>
    public ICollection<FavoriteBeer> Favorites { get; set; } = new List<FavoriteBeer>();
}
