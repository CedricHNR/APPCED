namespace BeerApp.Web.Models;

using Microsoft.AspNetCore.Identity;

/// <summary>
/// Represents an application user in the BeerApp system.
/// Extends the standard ASP.NET Core Identity IdentityUser to add custom user properties
/// such as personal information and favorite beer collection.
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>
    /// Gets or sets the user's first name. This field is optional.
    /// Used for personalization and display purposes in the application.
    /// </summary>
    public string? FirstName { get; set; }

    /// <summary>
    /// Gets or sets the user's last name. This field is optional.
    /// Used for personalization and display purposes in the application.
    /// </summary>
    public string? LastName { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the user account was created (UTC).
    /// Defaults to the current UTC time when the user registers.
    /// Useful for analytics and account age tracking.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets the collection of beers that this user has marked as favorites.
    /// This is a one-to-many relationship where a user can have multiple favorite beers.
    /// Enables users to build their personal beer collection and add ratings/comments.
    /// </summary>
    public ICollection<FavoriteBeer> FavoriteBeers { get; set; } = new List<FavoriteBeer>();
}
