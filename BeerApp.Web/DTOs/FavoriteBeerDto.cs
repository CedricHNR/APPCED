namespace BeerApp.Web.DTOs;

/// <summary>
/// Data Transfer Object for displaying a user's favorite beer with all related information.
/// This DTO provides a complete view of a favorite beer including beer details and user ratings/comments.
/// Used primarily in the API and view models when displaying a user's favorite collection.
/// </summary>
public class FavoriteBeerDto
{
    /// <summary>
    /// Gets or sets the unique identifier for this favorite entry.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier for the favorite beer.
    /// References the Beer model in the database.
    /// </summary>
    public int BeerId { get; set; }

    /// <summary>
    /// Gets or sets the name of the beer that is in favorites.
    /// This is a required field and denormalized from the Beer entity.
    /// </summary>
    public required string BeerName { get; set; }

    /// <summary>
    /// Gets or sets the name of the brewery that produces this favorite beer.
    /// This is a required field and denormalized from the Brewery entity.
    /// </summary>
    public required string BreweryName { get; set; }

    /// <summary>
    /// Gets or sets the style of this favorite beer (e.g., "IPA", "Stout").
    /// This is a required field and denormalized from the Style entity.
    /// </summary>
    public required string StyleName { get; set; }

    /// <summary>
    /// Gets or sets the country origin of this favorite beer.
    /// This is a required field and denormalized from the Country entity.
    /// </summary>
    public required string CountryName { get; set; }

    /// <summary>
    /// Gets or sets the alcohol by volume (ABV) percentage of the favorite beer.
    /// </summary>
    public decimal ABV { get; set; }

    /// <summary>
    /// Gets or sets the International Bitterness Units (IBU) value. This is optional.
    /// Measures the bitterness from hops in the beer.
    /// </summary>
    public int? IBU { get; set; }

    /// <summary>
    /// Gets or sets the description of the beer. This field is optional.
    /// Contains tasting notes and flavor characteristics.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the image URL for the beer. This field is optional.
    /// Used for displaying the beer's visual representation.
    /// </summary>
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Gets or sets the user's personal rating for this beer.
    /// Typically a value from 0-5 representing star ratings.
    /// </summary>
    public int PersonalRating { get; set; }

    /// <summary>
    /// Gets or sets the user's personal tasting note or comment about this beer. This field is optional.
    /// Allows the user to record their personal impressions and experiences.
    /// </summary>
    public string? PersonalComment { get; set; }

    /// <summary>
    /// Gets or sets the date and time when this beer was added to favorites (UTC).
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the date and time of the last update to this favorite entry (UTC). This field is optional.
    /// Only set if the user has updated their rating or comment.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}

/// <summary>
/// Data Transfer Object for creating a new favorite beer entry.
/// This DTO is used when a user adds a beer to their favorites with initial rating and comment.
/// </summary>
public class CreateFavoriteBeerDto
{
    /// <summary>
    /// Gets or sets the ID of the beer being added to favorites.
    /// This is a required field that references the Beer to be favorited.
    /// </summary>
    public int BeerId { get; set; }

    /// <summary>
    /// Gets or sets the initial personal rating for the beer.
    /// Typically a value from 0-5 stars. Defaults to 0 if not provided.
    /// </summary>
    public int PersonalRating { get; set; } = 0;

    /// <summary>
    /// Gets or sets the initial personal comment or tasting note. This field is optional.
    /// Allows the user to immediately add their first impression when favoriting.
    /// </summary>
    public string? PersonalComment { get; set; }
}

/// <summary>
/// Data Transfer Object for updating a favorite beer entry.
/// This DTO is used when a user modifies their rating or comment for an already favorited beer.
/// </summary>
public class UpdateFavoriteBeerDto
{
    /// <summary>
    /// Gets or sets the updated personal rating for the beer.
    /// Typically a value from 0-5 stars representing the user's new rating.
    /// </summary>
    public int PersonalRating { get; set; }

    /// <summary>
    /// Gets or sets the updated personal comment or tasting note. This field is optional.
    /// Allows the user to update their impressions of the beer.
    /// </summary>
    public string? PersonalComment { get; set; }
}
