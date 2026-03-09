namespace BeerApp.Web.Controllers;

using BeerApp.Web.DTOs;
using BeerApp.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// FavoritesController - Gère les favoris utilisateur (MVC)
/// CRUD complet:
/// - READ: Afficher liste et détails des favoris
/// - CREATE: Ajouter une bière en favori
/// - UPDATE: Modifier la note personnelle et commentaire
/// - DELETE: Supprimer un favori
/// Authentification requise pour toutes les actions
/// </summary>
[Authorize]
public class FavoritesController : Controller
{
    private readonly IFavoriteService _favoriteService;
    private readonly IBeerService _beerService;
    private readonly UserManager<Models.ApplicationUser> _userManager;
    private readonly ILogger<FavoritesController> _logger;

    public FavoritesController(
        IFavoriteService favoriteService,
        IBeerService beerService,
        UserManager<Models.ApplicationUser> userManager,
        ILogger<FavoritesController> logger)
    {
        _favoriteService = favoriteService;
        _beerService = beerService;
        _userManager = userManager;
        _logger = logger;
    }

    /// <summary>
    /// Index - Affiche la liste de tous les favoris de l'utilisateur connecté
    /// Affiche pour chaque favori:
    /// - Image de la bière
    /// - Nom, brasserie, style, pays
    /// - ABV, IBU
    /// - Note personnelle (étoiles)
    /// - Commentaire personnel
    /// </summary>
    /// <returns>Vue Index.cshtml avec la liste des favoris</returns>
    public async Task<IActionResult> Index()
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                _logger.LogWarning("Utilisateur non authentifié");
                return Unauthorized();
            }

            _logger.LogInformation("Affichage favoris pour l'utilisateur {UserId}", user.Id);

            // Récupère tous les favoris de l'utilisateur
            var favorites = await _favoriteService.GetUserFavoritesAsync(user.Id);

            return View(favorites);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors du chargement des favoris");
            ViewData["ErrorMessage"] = "Erreur lors du chargement de vos favoris";
            return View(new List<FavoriteBeerDto>());
        }
    }

    /// <summary>
    /// Detail - Affiche les détails complets d'un favori
    /// Permet de voir et modifier:
    /// - Tous les détails de la bière
    /// - Note personnelle
    /// - Commentaire personnel
    /// - Boutons éditer/supprimer
    /// </summary>
    /// <param name="id">ID du favori</param>
    /// <returns>Vue Detail.cshtml avec le détail du favori</returns>
    public async Task<IActionResult> Detail(int id)
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
                return Unauthorized();

            _logger.LogInformation("Affichage détail favori {FavoriteId} pour {UserId}", id, user.Id);

            // Récupère le favori (vérifie que c'est bien celui de l'utilisateur)
            var favorite = await _favoriteService.GetFavoriteAsync(id, user.Id);

            if (favorite is null)
            {
                _logger.LogWarning("Favori {FavoriteId} non trouvé pour {UserId}", id, user.Id);
                return NotFound("Favori non trouvé");
            }

            return View(favorite);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors du chargement du favori {FavoriteId}", id);
            ViewData["ErrorMessage"] = "Erreur lors du chargement du favori";
            return StatusCode(500, "Erreur serveur");
        }
    }

    /// <summary>
    /// Create (GET) - Affiche le formulaire d'ajout d'une bière en favori
    /// Affiche les détails de la bière et un formulaire pour:
    /// - Note personnelle (0-5)
    /// - Commentaire personnel
    /// </summary>
    /// <param name="beerId">ID de la bière à ajouter en favori</param>
    /// <returns>Vue Create.cshtml avec le formulaire</returns>
    [HttpGet]
    public async Task<IActionResult> Create(int beerId)
    {
        try
        {
            _logger.LogInformation("Affichage formulaire ajout favori pour bière {BeerId}", beerId);

            if (beerId <= 0)
            {
                return NotFound("Bière non valide");
            }

            // Récupère les détails de la bière
            var beer = await _beerService.GetBeerByIdAsync(beerId);

            if (beer is null)
            {
                _logger.LogWarning("Bière {BeerId} introuvable", beerId);
                return NotFound("Bière non trouvée");
            }

            // Crée le DTO de création
            var createDto = new CreateFavoriteBeerDto { BeerId = beerId };

            // Passe la bière à la vue pour l'afficher
            ViewData["Beer"] = beer;

            return View(createDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de l'affichage du formulaire d'ajout en favori");
            return StatusCode(500, "Erreur serveur");
        }
    }

    /// <summary>
    /// Create (POST) - Ajoute une bière aux favoris
    /// Valide et crée un nouveau favori avec:
    /// - La bière sélectionnée
    /// - La note personnelle (0-5)
    /// - Le commentaire personnel
    /// Empêche les doublons (une bière ne peut être en favori qu'une fois)
    /// </summary>
    /// <param name="dto">DTO contenant l'ID bière et les données personnelles</param>
    /// <returns>Redirection vers Index en cas de succès, ou vue Create avec erreur</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateFavoriteBeerDto dto)
    {
        try
        {
            // Valide l'ID de la bière
            if (dto.BeerId <= 0)
            {
                ModelState.AddModelError("", "Bière non valide");
                return View(dto);
            }

            // Valide la note
            if (dto.PersonalRating < 0 || dto.PersonalRating > 5)
            {
                ModelState.AddModelError("PersonalRating", "La note doit être entre 0 et 5");
                return View(dto);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user is null)
                return Unauthorized();

            _logger.LogInformation(
                "Ajout en favori - UserId: {UserId}, BeerId: {BeerId}, Rating: {Rating}",
                user.Id, dto.BeerId, dto.PersonalRating);

            // Ajoute la bière aux favoris
            await _favoriteService.AddFavoriteAsync(user.Id, dto);

            TempData["SuccessMessage"] = "Bière ajoutée à vos favoris !";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            // Cas: la bière est déjà en favori
            _logger.LogWarning(ex, "Tentative d'ajout de doublon en favori");
            ModelState.AddModelError("", "Cette bière est déjà dans vos favoris");
            ViewData["Beer"] = await _beerService.GetBeerByIdAsync(dto.BeerId);
            return View(dto);
        }
        catch (KeyNotFoundException ex)
        {
            // Cas: la bière n'existe pas
            _logger.LogWarning(ex, "Bière non trouvée lors de l'ajout en favori");
            ModelState.AddModelError("", "La bière n'existe pas");
            return View(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de l'ajout du favori");
            ModelState.AddModelError("", "Erreur lors de l'ajout du favori. Veuillez réessayer.");
            return View(dto);
        }
    }

    /// <summary>
    /// Edit (GET) - Affiche le formulaire d'édition d'un favori
    /// Permet de modifier:
    /// - Note personnelle (0-5)
    /// - Commentaire personnel
    /// </summary>
    /// <param name="id">ID du favori à éditer</param>
    /// <returns>Vue Edit.cshtml avec le formulaire</returns>
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
                return Unauthorized();

            _logger.LogInformation("Affichage formulaire édition favori {FavoriteId}", id);

            // Récupère le favori (vérifie l'appartenance à l'utilisateur)
            var favorite = await _favoriteService.GetFavoriteAsync(id, user.Id);

            if (favorite is null)
            {
                _logger.LogWarning("Favori {FavoriteId} non trouvé", id);
                return NotFound("Favori non trouvé");
            }

            // Prépare le DTO de mise à jour
            var updateDto = new UpdateFavoriteBeerDto
            {
                PersonalRating = favorite.PersonalRating,
                PersonalComment = favorite.PersonalComment
            };

            // Passe l'ID et le nom de la bière pour l'affichage
            ViewData["FavoriteId"] = id;
            ViewData["BeerName"] = favorite.BeerName;

            return View(updateDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de l'affichage du formulaire d'édition");
            return StatusCode(500, "Erreur serveur");
        }
    }

    /// <summary>
    /// Edit (POST) - Met à jour un favori
    /// Valide et met à jour:
    /// - Note personnelle (0-5)
    /// - Commentaire personnel
    /// </summary>
    /// <param name="id">ID du favori à mettre à jour</param>
    /// <param name="dto">DTO contenant la note et le commentaire</param>
    /// <returns>Redirection vers Detail en cas de succès, ou vue Edit avec erreur</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateFavoriteBeerDto dto)
    {
        try
        {
            // Valide la note
            if (dto.PersonalRating < 0 || dto.PersonalRating > 5)
            {
                ModelState.AddModelError("PersonalRating", "La note doit être entre 0 et 5");
                return View(dto);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user is null)
                return Unauthorized();

            _logger.LogInformation(
                "Mise à jour favori {FavoriteId} - UserId: {UserId}, Rating: {Rating}",
                id, user.Id, dto.PersonalRating);

            // Met à jour le favori
            await _favoriteService.UpdateFavoriteAsync(id, user.Id, dto);

            TempData["SuccessMessage"] = "Favori mis à jour !";
            return RedirectToAction(nameof(Detail), new { id });
        }
        catch (KeyNotFoundException ex)
        {
            // Cas: le favori n'existe pas ou n'appartient pas à l'utilisateur
            _logger.LogWarning(ex, "Favori {FavoriteId} non trouvé", id);
            return NotFound("Favori non trouvé");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la mise à jour du favori {FavoriteId}", id);
            ModelState.AddModelError("", "Erreur lors de la mise à jour. Veuillez réessayer.");
            return View(dto);
        }
    }

    /// <summary>
    /// Delete (POST) - Supprime un favori
    /// Supprime définitivement le favori de la base de données
    /// </summary>
    /// <param name="id">ID du favori à supprimer</param>
    /// <returns>Redirection vers Index en cas de succès</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
                return Unauthorized();

            _logger.LogInformation("Suppression favori {FavoriteId} pour {UserId}", id, user.Id);

            // Supprime le favori (vérifie l'appartenance)
            await _favoriteService.DeleteFavoriteAsync(id, user.Id);

            TempData["SuccessMessage"] = "Favori supprimé !";
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException ex)
        {
            // Cas: le favori n'existe pas ou n'appartient pas à l'utilisateur
            _logger.LogWarning(ex, "Favori {FavoriteId} non trouvé", id);
            return NotFound("Favori non trouvé");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la suppression du favori {FavoriteId}", id);
            TempData["ErrorMessage"] = "Erreur lors de la suppression du favori";
            return RedirectToAction(nameof(Index));
        }
    }
}
