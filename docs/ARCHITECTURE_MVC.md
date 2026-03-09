# BeerApp - Architecture MVC

## 🎯 Architecture

Ce projet utilise **ASP.NET Core MVC** classique avec une **API REST séparée** :

```
┌─────────────────────────────────┐
│   Browser (Client)              │
│   - MVC Views (.cshtml)         │
│   - Traditional HTML Forms      │
│   - JavaScript (Bootstrap)      │
└──────────────┬──────────────────┘
               │
       ┌───────▼────────┐
       │  ASP.NET Core  │
       │  MVC + Identity│
       └───────┬────────┘
               │
        ┌──────┴────────┐
        │               │
   ┌────▼────┐   ┌────▼────┐
   │ MVC      │   │ REST API│
   │Rendering │   │JSON     │
   │          │   │         │
   └──────────┘   └────┬────┘
                       │
                ┌──────▴──────┐
                │  EF Core +  │
                │   SQLite    │
                └─────────────┘
```

## 📁 Structure des Dossiers MVC

```
BeerApp.Web/
├── Controllers/
│   ├── HomeController.cs      # Pages publiques
│   ├── BeersController.cs    # Affichage des bières
│   ├── FavoritesController.cs # Gestion des favoris (auth requise)
│   ├── AccountController.cs   # Inscription/Connexion/Déconnexion
│   │
│   └── Api/                   # API REST (JSON)
│       ├── BeersController.cs (API, pas MVC)
│       └── FavoritesController.cs (API, pas MVC)
│
├── Views/                     # Razor Templates (.cshtml)
│   ├── _ViewImports.cshtml   # Imports globaux
│   ├── _ViewStart.cshtml     # Config layout défaut
│   │
│   ├── Shared/
│   │   └── _Layout.cshtml     # Layout principal (navbar, footer)
│   │
│   ├── Home/
│   │   └── Index.cshtml
│   │
│   ├── Beers/
│   │   ├── Index.cshtml       # Liste paginée
│   │   └── Detail.cshtml      # Détails d'une bière
│   │
│   ├── Favorites/
│   │   ├── Index.cshtml       # Mes favoris
│   │   ├── Detail.cshtml      # Détail d'un favori
│   │   ├── Create.cshtml      # Créer un favori
│   │   └── Edit.cshtml        # Éditer un favori
│   │
│   └── Account/
│       ├── Register.cshtml
│       └── Login.cshtml
│
├── Models/               # Entités métier (EF Core)
│   ├── Beer.cs
│   ├── Brewery.cs
│   ├── Country.cs
│   ├── Style.cs
│   ├── FavoriteBeer.cs
│   └── ApplicationUser.cs
│
├── Services/            # Business Logic
│   ├── IBeerService.cs
│   ├── BeerService.cs
│   ├── IFavoriteService.cs
│   └── FavoriteService.cs
│
├── DTOs/               # Data Transfer Objects
│   ├── BeerDto.cs
│   └── FavoriteBeerDto.cs
│
├── Data/               # EF Core DbContext
│   ├── ApplicationDbContext.cs
│   └── Seed/
│       └── BeerDataSeeder.cs
│
├── wwwroot/
│   └── css/
│       └── app.css      # Thème brasserie
│
├── Program.cs          # Configuration MVC
├── _Host.cshtml        # Bootstrap view (ancien, pas utilisé)
└── appsettings.json
```

## 🚀 Architecture ASP.NET Core MVC

| Composant       | Description                                    |
| --------------- | ---------------------------------------------- |
| **Model**       | Données (EF Core entities, ViewModels)         |
| **View**        | Présentation (Razor templates .cshtml)         |
| **Controller**  | Logique métier (traite reqêtes HTTP)           |
| **Services**    | Business logic (injection dépendances)         |
| **Routing**     | Mappe URLs aux Controllers/Actions              |
| **Rendu**       | Côté serveur → HTML envoyé au navigateur       |

### Cycle de Vie MVC

1. Client envoie requête HTTP → URL router
2. Router mappe à Controller.Action
3. Action exécute la logique métier avec les Services
4. Action retourne View avec Model
5. Razor rend le HTML
6. HTML est envoyé au client

## 🔌 Routing MVC

La route MVC par défaut est :
```
/{Controller}/{Action}/{id?}
```

Exemples :
- `/home/index` → HomeController.Index()
- `/beers` → BeersController.Index()
- `/beers/detail/5` → BeersController.Detail(5)
- `/favorites` → FavoritesController.Index() (Authorize)
- `/account/register` → AccountController.Register()

## 📝 Points Impactants

### ViewData
Les données passées des Controllers aux Views utilisent `ViewData` :
```csharp
// Dans le Controller
ViewData["Title"] = "Ma Page";
ViewData["Message"] = "Bienvenue";

// Dans la View
<h1>@ViewData["Title"]</h1>
<p>@ViewData["Message"]</p>
```

### Model Binding
Les paramètres URL/Form sont automatiquement mappés :
```csharp
// URL: /beers/detail/5
public IActionResult Detail(int id) // id = 5
```

### Tag Helpers
Razor utilise les Tag Helpers pour générer le HTML :
```html
<!-- Génère un formulaire de connexion -->
<form asp-controller="Account" asp-action="Login" method="post">
    @Html.AntiForgeryToken() <!-- Protection CSRF -->
</form>
```

## 🔒 Authentification

L'authentification fonctionne de la même manière avec `[Authorize]` :
```csharp
[Authorize]
public class FavoritesController : Controller
{
    // Seuls les utilisateurs authentifiés peuvent accéder
}
```

Les claims utilisateur sont accessibles via `User` :
```razor
@if (User?.Identity?.IsAuthenticated ?? false)
{
    <p>Connecté sous @User.Identity?.Name</p>
}
```

## 📋 Checklist de Démarrage

1. ✅ Modèles EF Core
2. ✅ Services métier
3. ✅ Controllers MVC
4. ✅ Views Razor
5. ✅ Configuration Identity
6. ✅ Seeding données
7. ✅ API REST (optionnelle)

## 🎓 Ressources

- [Microsoft Docs - ASP.NET Core MVC](https://docs.microsoft.com/en-us/aspnet/core/mvc/overview)
- [Razor Syntax](https://docs.microsoft.com/en-us/aspnet/core/mvc/views/razor)
- [Tag Helpers](https://docs.microsoft.com/en-us/aspnet/core/mvc/views/tag-helpers/intro)
