namespace BeerApp.Web.Controllers;

using BeerApp.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// AccountController - Gère l'authentification et les comptes utilisateur
/// Fonctionnalités:
/// - Register: Crée un nouveau compte utilisateur
/// - Login: Authentifie un utilisateur existant
/// - Logout: Déconnecte l'utilisateur actuel
/// </summary>
public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ILogger<AccountController> _logger;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ILogger<AccountController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _logger = logger;
    }

    /// <summary>
    /// Register (GET) - Affiche le formulaire d'inscription
    /// Formulaire pour créer un nouveau compte avec:
    /// - Email (doit être unique)
    /// - Mot de passe (min 6 chars, 1 majuscule, 1 minuscule, 1 chiffre)
    /// - Confirmation du mot de passe
    /// </summary>
    /// <returns>Vue Register.cshtml avec le formulaire</returns>
    [HttpGet]
    public IActionResult Register()
    {
        _logger.LogInformation("Affichage formulaire d'inscription");
        return View();
    }

    /// <summary>
    /// Register (POST) - Crée un nouveau compte utilisateur
    /// Valide:
    /// - Email doit être unique
    /// - Mot de passe doit respecter la politique de sécurité Identity
    /// - Les deux mots de passe doivent correspondre
    /// En cas de succès, connecte automatiquement l'utilisateur
    /// </summary>
    /// <param name="email">Email de l'utilisateur</param>
    /// <param name="password">Mot de passe</param>
    /// <param name="confirmPassword">Confirmation du mot de passe</param>
    /// <returns>Redirection vers l'accueil en cas de succès, ou vue Register avec erreurs</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(
        string email,
        string password,
        string confirmPassword)
    {
        try
        {
            // Valide les entrées
            if (string.IsNullOrWhiteSpace(email))
            {
                ModelState.AddModelError("email", "L'email est requis");
                return View();
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("password", "Le mot de passe est requis");
                return View();
            }

            if (password != confirmPassword)
            {
                ModelState.AddModelError("confirmPassword", "Les mots de passe ne correspondent pas");
                return View();
            }

            _logger.LogInformation("Tentative d'inscription pour l'email {Email}", email);

            // Crée un nouvel utilisateur
            var user = new ApplicationUser { UserName = email, Email = email };
            var result = await _userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                // Affiche les erreurs d'Identity
                foreach (var error in result.Errors)
                {
                    _logger.LogWarning("Erreur création utilisateur: {ErrorCode} - {ErrorMessage}",
                        error.Code, error.Description);
                    ModelState.AddModelError("", error.Description);
                }
                return View();
            }

            _logger.LogInformation("Utilisateur {Email} créé avec succès", email);

            // Connecte automatiquement l'utilisateur
            await _signInManager.SignInAsync(user, false);

            TempData["SuccessMessage"] = "Bienvenue ! Votre compte a été créé.";
            return RedirectToAction("Index", "Home");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de l'inscription");
            ModelState.AddModelError("", "Une erreur s'est produite lors de l'inscription");
            return View();
        }
    }

    /// <summary>
    /// Login (GET) - Affiche le formulaire de connexion
    /// Formulaire pour s'authentifier avec:
    /// - Email
    /// - Mot de passe
    /// - Case "Se souvenir de moi" (pour conserver la session)
    /// </summary>
    /// <returns>Vue Login.cshtml avec le formulaire</returns>
    [HttpGet]
    public IActionResult Login()
    {
        _logger.LogInformation("Affichage formulaire de connexion");
        return View();
    }

    /// <summary>
    /// Login (POST) - Authentifie un utilisateur
    /// Valide les identifiants et crée une session
    /// Supporte "Se souvenir de moi" pour une session persistante
    /// En cas d'erreur, affiche un message générique (sans révéler si email existe)
    /// </summary>
    /// <param name="email">Email de l'utilisateur</param>
    /// <param name="password">Mot de passe</param>
    /// <param name="rememberMe">Si true, la session persiste après fermeture du navigateur</param>
    /// <returns>Redirection vers l'accueil en cas de succès, ou vue Login avec erreur</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        string email,
        string password,
        bool rememberMe = false)
    {
        try
        {
            // Valide les entrées
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Email et mot de passe sont requis");
                return View();
            }

            _logger.LogInformation("Tentative de connexion pour {Email}", email);

            // Tente de s'authentifier
            var result = await _signInManager.PasswordSignInAsync(
                email,
                password,
                rememberMe,
                lockoutOnFailure: true);

            if (result.Succeeded)
            {
                _logger.LogInformation("Connexion réussie pour {Email}", email);
                TempData["SuccessMessage"] = $"Bienvenue {email}!";
                return RedirectToAction("Index", "Home");
            }

            if (result.IsLockedOut)
            {
                _logger.LogWarning("Compte verrouillé pour {Email}", email);
                ModelState.AddModelError("", "Votre compte a été verrouillé. Veuillez réessayer plus tard.");
                return View();
            }

            // Message générique pour ne pas révéler si l'email existe
            _logger.LogWarning("Identifiants invalides pour {Email}", email);
            ModelState.AddModelError("", "Email ou mot de passe invalide");
            return View();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la connexion");
            ModelState.AddModelError("", "Une erreur s'est produite lors de la connexion");
            return View();
        }
    }

    /// <summary>
    /// Logout - Déconnecte l'utilisateur actuel
    /// Détruit la session et supprime les cookies d'authentification
    /// </summary>
    /// <returns>Redirection vers l'accueil</returns>
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);
            _logger.LogInformation("Déconnexion de l'utilisateur {Email}", user?.Email ?? "Unknown");

            // Déconnecte l'utilisateur
            await _signInManager.SignOutAsync();

            TempData["SuccessMessage"] = "Vous avez été déconnecté.";
            return RedirectToAction("Index", "Home");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la déconnexion");
            return RedirectToAction("Index", "Home");
        }
    }
}
