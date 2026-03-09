namespace BeerApp.Web.Controllers.Api;

using BeerApp.Web.Services;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// API REST - BeersController
/// Endpoints publics pour récupérer les données de bières en JSON
/// Supporte pagination, filtrage, et recherche
/// Utilisé par l'API Swagger et les clients externes
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class BeersController : ControllerBase
{
    private readonly IBeerService _beerService;
    private readonly ILogger<BeersController> _logger;

    public BeersController(IBeerService beerService, ILogger<BeersController> logger)
    {
        _beerService = beerService;
        _logger = logger;
    }

    /// <summary>
    /// GET /api/beers
    /// Récupère une liste paginée de bières avec filtres et recherche
    /// </summary>
    /// <param name="pageNumber">Numéro de page (défaut: 1)</param>
    /// <param name="pageSize">Articles par page (défaut: 10, max: 100)</param>
    /// <param name="styleId">ID du style pour filtrer (optionnel)</param>
    /// <param name="countryId">ID du pays pour filtrer (optionnel)</param>
    /// <param name="searchTerm">Terme de recherche (optionnel)</param>
    /// <returns>Objet JSON contenant la liste des bières et les infos de pagination</returns>
    [HttpGet]
    public async Task<IActionResult> GetBeers(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? styleId = null,
        [FromQuery] string? countryId = null,
        [FromQuery] string? searchTerm = null)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;

        var (beers, totalCount) = await _beerService.GetBeersAsync(pageNumber, pageSize, styleId, countryId, searchTerm);

        return Ok(new
        {
            data = beers,
            pagination = new
            {
                pageNumber,
                pageSize,
                totalCount,
                totalPages = (totalCount + pageSize - 1) / pageSize
            }
        });
    }

    /// <summary>
    /// GET /api/beers/{id}
    /// Récupère les détails complets d'une bière spécifique
    /// </summary>
    /// <param name="id">ID de la bière</param>
    /// <returns>Objet JSON avec les détails de la bière</returns>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetBeerById(int id)
    {
        var beer = await _beerService.GetBeerByIdAsync(id);
        if (beer is null)
            return NotFound(new { message = "Bière non trouvée" });

        return Ok(beer);
    }

    /// <summary>
    /// GET /api/beers/styles/all
    /// Récupère la liste de tous les styles de bière disponibles
    /// </summary>
    /// <returns>Array JSON des styles</returns>
    [HttpGet("styles/all")]
    public async Task<IActionResult> GetStyles()
    {
        var styles = await _beerService.GetStylesAsync();
        return Ok(styles);
    }
}
