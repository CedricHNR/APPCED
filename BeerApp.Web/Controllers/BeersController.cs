namespace BeerApp.Web.Controllers;

using BeerApp.Web.Models;
using BeerApp.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Manages beer catalog viewing and CRUD operations for authenticated users.
/// Provides MVC actions for displaying beers with server-side pagination, filtering, and searching.
/// Supports CRUD operations (Create, Read, Update, Delete) for beers when users are authenticated.
/// All requests are logged for audit trails and debugging purposes.
/// </summary>
public class BeersController : Controller
{
    private readonly IBeerService _beerService;
    private readonly ILogger<BeersController> _logger;

    /// <summary>
    /// Initializes a new instance of the BeersController class.
    /// </summary>
    /// <param name="beerService">The beer service for data access and business logic.</param>
    /// <param name="logger">The logger for recording information and errors.</param>
    public BeersController(IBeerService beerService, ILogger<BeersController> logger)
    {
        _beerService = beerService;
        _logger = logger;
    }

    /// <summary>
    /// Displays a paginated list of beers with optional filtering and searching.
    /// Supports server-side pagination, filtering by style and country, and free-text search.
    /// This action is publicly accessible and does not require authentication.
    /// </summary>
    /// <param name="pageNumber">The page number for pagination (1-based). Defaults to 1.</param>
    /// <param name="pageSize">The number of beers per page. Defaults to 10, maximum 100.</param>
    /// <param name="styleId">Optional beer style ID filter. Only beers with this style are displayed.</param>
    /// <param name="countryId">Optional country ID filter. Only beers from breweries in this country are displayed.</param>
    /// <param name="searchTerm">Optional search term for filtering by beer name or description (case-insensitive).</param>
    /// <returns>The Index.cshtml view containing the paginated list of beers and filter parameters.</returns>
    /// <remarks>
    /// Page parameters are validated and corrected to prevent invalid queries:
    /// - pageNumber is set to 1 if less than 1
    /// - pageSize is set to 10 if outside the [1, 100] range
    /// Errors during data retrieval are logged and displayed to the user.
    /// </remarks>
    public async Task<IActionResult> Index(
        int pageNumber = 1,
        int pageSize = 10,
        string? styleId = null,
        string? countryId = null,
        string? searchTerm = null)
    {
        try
        {
            // Validate and correct invalid pagination parameters to prevent bad queries
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            // Log the search request for audit trail and debugging
            _logger.LogInformation(
                "Beer search - Page: {PageNum}, Style: {Style}, Country: {Country}, Search: {Search}",
                pageNumber, styleId ?? "All", countryId ?? "All", searchTerm ?? "");

            // Retrieve beers from service with filters and pagination
            var (beers, totalCount) = await _beerService.GetBeersAsync(
                pageNumber,
                pageSize,
                styleId,
                countryId,
                searchTerm);

            // Calculate total number of pages for pagination UI (ceiling division formula)
            var totalPages = (totalCount + pageSize - 1) / pageSize;

            // Pass pagination and filter parameters to view for display and navigation
            ViewData["PageNumber"] = pageNumber;
            ViewData["PageSize"] = pageSize;
            ViewData["TotalPages"] = totalPages;
            ViewData["TotalCount"] = totalCount;
            ViewData["SelectedStyle"] = styleId;
            ViewData["SelectedCountry"] = countryId;
            ViewData["SearchTerm"] = searchTerm;

            return View(beers);
        }
        catch (Exception ex)
        {
            // Log error for debugging and provide user-friendly error message
            _logger.LogError(ex, "Error loading beer list");
            ViewData["ErrorMessage"] = "Error loading beers. Please try again.";
            return View(new List<DTOs.BeerDto>());
        }
    }

    /// <summary>
    /// Detail - Affiche les détails complets d'une bière
    /// Affiche:
    /// - Nom, brasserie, style, pays
    /// - ABV, IBU
    /// - Description complète
    /// - Food pairing recommendations
    /// - Température de service
    /// - Bouton pour ajouter aux favoris (si connecté)
    /// </summary>
    /// <param name="id">ID de la bière à afficher</param>
    /// <returns>Vue Detail.cshtml avec les détails de la bière</returns>
    public async Task<IActionResult> Detail(int id)
    {
        try
        {
            _logger.LogInformation("Chargement détails bière {BeerId}", id);

            if (id <= 0)
            {
                _logger.LogWarning("ID de bière invalide: {BeerId}", id);
                return NotFound("Bière non trouvée");
            }

            // Récupère la bière depuis le service
            var beer = await _beerService.GetBeerByIdAsync(id);

            if (beer is null)
            {
                _logger.LogWarning("Bière {BeerId} introuvable", id);
                return NotFound("Bière non trouvée");
            }

            return View(beer);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors du chargement de la bière {BeerId}", id);
            ViewData["ErrorMessage"] = "Erreur lors du chargement de la bière";
            return StatusCode(500, "Erreur serveur");
        }
    }

    /// <summary>
    /// Create (GET) - Affiche le formulaire d'ajout d'une bière
    /// Accessible uniquement aux utilisateurs connectés
    /// </summary>
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        try
        {
            ViewData["Countries"] = await _beerService.GetCountriesAsync();
            ViewData["Styles"] = await _beerService.GetAllStylesAsync();
            return View();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de l'affichage du formulaire de création");
            return StatusCode(500, "Erreur serveur");
        }
    }

    /// <summary>
    /// Create (POST) - Crée une nouvelle bière
    /// </summary>
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Beer beer)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                ViewData["Countries"] = await _beerService.GetCountriesAsync();
                ViewData["Styles"] = await _beerService.GetAllStylesAsync();
                return View(beer);
            }

            _logger.LogInformation("Création d'une nouvelle bière: {BeerName}", beer.Name);

            await _beerService.CreateBeerAsync(beer);

            TempData["SuccessMessage"] = "Bière ajoutée avec succès !";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la création d'une bière");
            ModelState.AddModelError("", "Erreur lors de l'ajout de la bière");
            ViewData["Countries"] = await _beerService.GetCountriesAsync();
            ViewData["Styles"] = await _beerService.GetAllStylesAsync();
            return View(beer);
        }
    }

    /// <summary>
    /// Edit (GET) - Affiche le formulaire d'édition d'une bière
    /// Accessible uniquement aux utilisateurs connectés
    /// </summary>
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            if (id <= 0)
                return NotFound("Bière non trouvée");

            var beer = await _beerService.GetBeerByIdAsync(id);
            if (beer is null)
                return NotFound("Bière non trouvée");

            ViewData["Countries"] = await _beerService.GetCountriesAsync();
            ViewData["Styles"] = await _beerService.GetAllStylesAsync();

            return View(beer);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de l'affichage du formulaire d'édition");
            return StatusCode(500, "Erreur serveur");
        }
    }

    /// <summary>
    /// Edit (POST) - Met à jour une bière
    /// </summary>
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Beer beer)
    {
        try
        {
            if (id != beer.Id)
                return BadRequest("ID de bière invalide");

            if (!ModelState.IsValid)
            {
                ViewData["Countries"] = await _beerService.GetCountriesAsync();
                ViewData["Styles"] = await _beerService.GetAllStylesAsync();
                return View(beer);
            }

            _logger.LogInformation("Édition de la bière {BeerId}", id);

            await _beerService.UpdateBeerAsync(id, beer);

            TempData["SuccessMessage"] = "Bière mise à jour avec succès !";
            return RedirectToAction(nameof(Detail), new { id = id });
        }
        catch (KeyNotFoundException)
        {
            return NotFound("Bière non trouvée");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la mise à jour de la bière {BeerId}", id);
            ModelState.AddModelError("", "Erreur lors de la mise à jour");
            ViewData["Countries"] = await _beerService.GetCountriesAsync();
            ViewData["Styles"] = await _beerService.GetAllStylesAsync();
            return View(beer);
        }
    }

    /// <summary>
    /// Delete (POST) - Supprime une bière
    /// Accessible uniquement aux utilisateurs connectés
    /// </summary>
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            if (id <= 0)
                return BadRequest("ID de bière invalide");

            _logger.LogInformation("Suppression de la bière {BeerId}", id);

            await _beerService.DeleteBeerAsync(id);

            TempData["SuccessMessage"] = "Bière supprimée avec succès !";
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound("Bière non trouvée");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la suppression de la bière {BeerId}", id);
            TempData["ErrorMessage"] = "Erreur lors de la suppression";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// DetailEdit (GET) - Affiche la page de détail en mode édition
    /// Permet aux utilisateurs connectés de modifier les informations de la bière directement depuis la page de détail
    /// Accessible uniquement aux utilisateurs authentifiés
    /// </summary>
    /// <param name="id">L'ID de la bière à éditer</param>
    /// <returns>Vue Detail.cshtml en mode édition avec les champs modifiables</returns>
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> DetailEdit(int id)
    {
        try
        {
            if (id <= 0)
            {
                _logger.LogWarning("ID de bière invalide pour l'édition: {BeerId}", id);
                return NotFound("Bière non trouvée");
            }

            _logger.LogInformation("Chargement mode édition pour la bière {BeerId}", id);

            var beer = await _beerService.GetBeerByIdAsync(id);
            if (beer is null)
            {
                _logger.LogWarning("Bière {BeerId} introuvable pour édition", id);
                return NotFound("Bière non trouvée");
            }

            ViewData["IsEditMode"] = true;
            return View("Detail", beer);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de l'affichage du mode édition pour la bière {BeerId}", id);
            ViewData["ErrorMessage"] = "Erreur lors du chargement du formulaire d'édition";
            return StatusCode(500, "Erreur serveur");
        }
    }

    /// <summary>
    /// UpdateDetail (POST) - Met à jour une bière directement depuis la page de détail
    /// Traite les modifications envoyées par le formulaire éditable de la page Detail.cshtml
    /// Valide les données avant la mise à jour et redirige vers la page de détail mise à jour
    /// </summary>
    /// <param name="id">L'ID de la bière à mettre à jour</param>
    /// <param name="name">Le nouveau nom de la bière (requis)</param>
    /// <param name="abv">Le nouveau pourcentage d'alcool ABV (requis)</param>
    /// <param name="ibu">La nouvelle valeur d'amertume IBU (optionnel)</param>
    /// <param name="description">La nouvelle description (optionnel)</param>
    /// <param name="foodPairing">Les nouveaux accords mets-bière (optionnel)</param>
    /// <returns>Redirection vers la page de détail mise à jour en mode affichage</returns>
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateDetail(
        int id,
        [FromForm] string name,
        [FromForm] decimal abv,
        [FromForm] int? ibu,
        [FromForm] string? description,
        [FromForm] string? foodPairing)
    {
        try
        {
            if (id <= 0)
            {
                _logger.LogWarning("ID de bière invalide pour la mise à jour: {BeerId}", id);
                return BadRequest("ID de bière invalide");
            }

            // Récupère la bière existante pour garder les informations non modifiables
            var existingBeer = await _beerService.GetBeerByIdAsync(id);
            if (existingBeer is null)
            {
                _logger.LogWarning("Bière {BeerId} introuvable pour mise à jour", id);
                return NotFound("Bière non trouvée");
            }

            // Valide les données requises
            if (string.IsNullOrWhiteSpace(name))
            {
                _logger.LogWarning("Tentative de mise à jour avec nom vide pour bière {BeerId}", id);
                ViewData["IsEditMode"] = true;
                ViewData["ErrorMessage"] = "Le nom de la bière est obligatoire";
                return View("Detail", existingBeer);
            }

            if (abv <= 0 || abv > 100)
            {
                _logger.LogWarning("Valeur ABV invalide pour bière {BeerId}: {ABV}", id, abv);
                ViewData["IsEditMode"] = true;
                ViewData["ErrorMessage"] = "L'ABV doit être entre 0 et 100";
                return View("Detail", existingBeer);
            }

            // Crée un objet Beer pour la mise à jour avec les données existantes
            var beerToUpdate = new Beer
            {
                Id = id,
                Name = name.Trim(),
                ABV = abv,
                IBU = ibu,
                Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
                FoodPairing = string.IsNullOrWhiteSpace(foodPairing) ? null : foodPairing.Trim(),
                BreweryId = existingBeer.BreweryId,
                StyleId = existingBeer.StyleId
            };

            _logger.LogInformation("Mise à jour de la bière {BeerId}: {BeerName}", id, name);

            await _beerService.UpdateBeerAsync(id, beerToUpdate);

            TempData["SuccessMessage"] = "Bière mise à jour avec succès !";
            return RedirectToAction(nameof(Detail), new { id = id });
        }
        catch (KeyNotFoundException)
        {
            _logger.LogWarning("Bière {BeerId} non trouvée lors de la mise à jour", id);
            return NotFound("Bière non trouvée");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la mise à jour directe de la bière {BeerId}", id);
            ViewData["IsEditMode"] = true;
            ViewData["ErrorMessage"] = "Erreur lors de la mise à jour de la bière";

            var beer = await _beerService.GetBeerByIdAsync(id);
            return beer is not null
                ? View("Detail", beer)
                : StatusCode(500, "Erreur serveur");
        }
    }
}
