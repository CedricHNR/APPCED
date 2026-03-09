namespace BeerApp.Web.Controllers.Api;

using BeerApp.Web.DTOs;
using BeerApp.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// API REST - FavoritesController
/// Endpoints protégés pour la gestion des favoris en JSON
/// CRUD complet: Create, Read, Update, Delete
/// Authentification requise pour tous les endpoints
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FavoritesController : ControllerBase
{
    private readonly IFavoriteService _favoriteService;
    private readonly UserManager<Models.ApplicationUser> _userManager;
    private readonly ILogger<FavoritesController> _logger;

    public FavoritesController(
        IFavoriteService favoriteService,
        UserManager<Models.ApplicationUser> userManager,
        ILogger<FavoritesController> logger)
    {
        _favoriteService = favoriteService;
        _userManager = userManager;
        _logger = logger;
    }

    /// <summary>
    /// GET /api/favorites
    /// Récupère tous les favoris de l'utilisateur connecté
    /// </summary>
    /// <returns>Array JSON des favoris</returns>
    [HttpGet]
    public async Task<IActionResult> GetMyFavorites()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
            return Unauthorized();

        var favorites = await _favoriteService.GetUserFavoritesAsync(user.Id);
        return Ok(favorites);
    }

    /// <summary>
    /// GET /api/favorites/{id}
    /// Récupère un favori spécifique par son ID
    /// </summary>
    /// <param name="id">ID du favori</param>
    /// <returns>Objet JSON du favori</returns>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetFavorite(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
            return Unauthorized();

        var favorite = await _favoriteService.GetFavoriteAsync(id, user.Id);
        if (favorite is null)
            return NotFound(new { message = "Favori non trouvé" });

        return Ok(favorite);
    }

    /// <summary>
    /// POST /api/favorites
    /// Ajoute une bière aux favoris de l'utilisateur
    /// Empêche les doublons (une bière ne peut être favorite qu'une fois)
    /// </summary>
    /// <param name="dto">Données du favori à créer</param>
    /// <returns>Objet JSON du favori créé</returns>
    [HttpPost]
    public async Task<IActionResult> AddFavorite([FromBody] CreateFavoriteBeerDto dto)
    {
        if (dto.BeerId <= 0)
            return BadRequest(new { message = "ID de bière invalide" });

        var user = await _userManager.GetUserAsync(User);
        if (user is null)
            return Unauthorized();

        try
        {
            var favorite = await _favoriteService.AddFavoriteAsync(user.Id, dto);
            return CreatedAtAction(nameof(GetFavorite), new { id = favorite.Id }, favorite);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// PUT /api/favorites/{id}
    /// Met à jour la note et le commentaire d'un favori
    /// </summary>
    /// <param name="id">ID du favori à mettre à jour</param>
    /// <param name="dto">Données mises à jour</param>
    /// <returns>204 NoContent en cas de succès</returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateFavorite(int id, [FromBody] UpdateFavoriteBeerDto dto)
    {
        if (dto.PersonalRating < 0 || dto.PersonalRating > 5)
            return BadRequest(new { message = "La note doit être entre 0 et 5" });

        var user = await _userManager.GetUserAsync(User);
        if (user is null)
            return Unauthorized();

        try
        {
            await _favoriteService.UpdateFavoriteAsync(id, user.Id, dto);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// DELETE /api/favorites/{id}
    /// Supprime un favori de l'utilisateur
    /// </summary>
    /// <param name="id">ID du favori à supprimer</param>
    /// <returns>204 NoContent en cas de succès</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFavorite(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
            return Unauthorized();

        try
        {
            await _favoriteService.DeleteFavoriteAsync(id, user.Id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// GET /api/favorites/check/{beerId}
    /// Vérifie si une bière est dans les favoris de l'utilisateur
    /// </summary>
    /// <param name="beerId">ID de la bière à vérifier</param>
    /// <returns>Objet JSON { isFavorite: boolean }</returns>
    [HttpGet("check/{beerId}")]
    public async Task<IActionResult> IsBeerFavorite(int beerId)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
            return Unauthorized();

        var isFavorite = await _favoriteService.IsBeerFavoriteAsync(beerId, user.Id);
        return Ok(new { isFavorite });
    }
}
