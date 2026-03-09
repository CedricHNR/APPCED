namespace BeerApp.Web.Controllers;

using BeerApp.Web.Services;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// HomeController - Gère les pages publiques d'accueil
/// </summary>
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Action Index - Affiche la page d'accueil
    /// </summary>
    /// <returns>Vue Index.cshtml de Home</returns>
    public IActionResult Index()
    {
        _logger.LogInformation("Accès page d'accueil");
        return View();
    }

    /// <summary>
    /// Action Error - Affiche la page d'erreur
    /// </summary>
    /// <returns>Vue Error.cshtml</returns>
    public IActionResult Error()
    {
        return View();
    }
}
