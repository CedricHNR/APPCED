namespace BeerApp.Web.Models;

/// <summary>
/// Represents a beer that has been marked as a favorite by a user.
/// This junction/linking table associates users with their favorite beers and allows users
/// to rate and comment on the beers they add to their favorites.
/// </summary>
public class FavoriteBeer
{
    /// <summary>
    /// Gets or sets the unique identifier for this favorite entry.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the user ID who marked the beer as a favorite.
    /// This is a required field that links to the AspNetUsers table through ApplicationUser.
    /// </summary>
    public required string UserId { get; set; }

    /// <summary>
    /// Gets or sets the foreign key reference to the beer that was marked as favorite.
    /// </summary>
    public int BeerId { get; set; }

    /// <summary>
    /// Gets or sets the beer navigation property that was marked as favorite.
    /// </summary>
    public Beer? Beer { get; set; }

    /// <summary>
    /// Gets or sets the personal rating given by the user to this beer.
    /// Valid range is 0-5 stars. Defaults to 0 if no rating is provided.
    /// </summary>
    public int PersonalRating { get; set; } = 0;

    /// <summary>
    /// Gets or sets the personal comment or tasting note added by the user for this beer.
    /// This field is optional and allows users to record their personal impressions.
    /// </summary>
    public string? PersonalComment { get; set; }

    /// <summary>
    /// Gets or sets the date and time when this beer was added to favorites (UTC).
    /// Defaults to the current UTC time when the favorite entry is created.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets the date and time of the last update to this favorite entry (UTC).
    /// This field is optional and only set when the user modifies their rating or comment.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}
