# 🍺 BeerApp - Craft Beer Favorite Manager

> 🍺 **Développé pour le pote de Cédric Heinrich** - Un projet complet de gestion de bières préférées

Une application web **ASP.NET Core MVC** permettant aux utilisateurs de découvrir, explorer et gérer leurs bières préférées.

**Construite avec:** C# • .NET 9 • ASP.NET Core MVC • Entity Framework Core • SQLite

---

## 🚀 Démarrage Rapide

```bash
# 1. Restaurer les dépendances
dotnet restore

# 2. Créer la base de données
cd BeerApp.Web
dotnet ef database update

# 3. Lancer l'application
dotnet run

# Accédez à: https://localhost:7001
```

## 📚 Documentation

Voir le dossier `/docs` pour la documentation complète:
- **README.md** - Guide complet et détaillé
- **ARCHITECTURE_MVC.md** - Architecture et structure MVC
- **INSTALLATION.md** - Instructions d'installation détaillées
- **QUICK_START.md** - Démarrage en 5 minutes
- **LANCEMENT_MVC.md** - Guide de lancement

## ✨ Fonctionnalités Principales

### 👤 **Authentification**
- Inscription et connexion sécurisées
- Gestion des sessions utilisateur
- Mots de passe hashés (PBKDF2)

### 🍺 **Gestion des Bières**
- **CRUD complet** sur le catalogue de bières (pour utilisateurs connectés)
- Pagination et filtrage
- Recherche par nom/description
- Vue détaillée avec specifications (ABV, IBU, etc.)

### ❤️ **Favoris**
- Ajouter/Retirer les bières en favoris
- Noter vos bières (0-5 étoiles)
- Ajouter des commentaires personnels
- Gérer votre collection personnelle

### 📊 **Base de données**
- **SQLite** local pour développement facile
- 12 bières seedées
- 10 brasseries
- 8 styles de bière
- 6 pays représentés

---

## 📁 Structure du Projet

```
BeerApp/
├── docs/                          # Documentation
│   ├── README.md
│   ├── ARCHITECTURE_MVC.md
│   ├── INSTALLATION.md
│   ├── QUICK_START.md
│   └── LANCEMENT_MVC.md
│
├── BeerApp.Web/                   # Application MVC principale
│   ├── Controllers/               # MVC Controllers
│   │   ├── HomeController.cs
│   │   ├── BeersController.cs     # CRUD Bières
│   │   ├── FavoritesController.cs # CRUD Favoris
│   │   ├── AccountController.cs   # Authentification
│   │   └── Api/                   # API REST endpoints
│   │
│   ├── Views/                     # Vues Razor (.cshtml)
│   │   ├── Shared/_Layout.cshtml  # Layout maître
│   │   ├── Home/
│   │   ├── Beers/                 # Lister, Créer, Éditer, Détails
│   │   ├── Favorites/             # CRUD Favoris
│   │   └── Account/               # Login/Register
│   │
│   ├── Models/                    # Entités Domain
│   │   ├── Beer, Brewery, Country, Style
│   │   ├── FavoriteBeer
│   │   └── ApplicationUser
│   │
│   ├── Services/                  # Business Logic
│   │   ├── IBeerService, BeerService
│   │   └── IFavoriteService, FavoriteService
│   │
│   ├── Data/                      # Data Access
│   │   ├── ApplicationDbContext.cs
│   │   └── Seed/BeerDataSeeder.cs
│   │
│   ├── DTOs/                      # Data Transfer Objects
│   ├── Migrations/                # EF Core Migrations
│   ├── wwwroot/css/               # Styles CSS personnalisés
│   └── appsettings.json           # Configuration
│
├── BeerApp.Tests/                 # Tests Unitaires (xUnit)
│   ├── Services/
│   │   ├── BeerServiceTests.cs    # 7 tests
│   │   └── FavoriteServiceTests.cs # 10 tests
│   └── BeerApp.Tests.csproj
│
├── BeerApp.sln                    # Solution .NET

└── .gitignore
```

---

## 🔐 Sécurité

- ✅ **Authentification ASP.NET Core Identity**
- ✅ **Protection CSRF** sur tous les formulaires
- ✅ **Validation serveur** robuste
- ✅ **Authorization `[Authorize]`** sur opérations sensibles
- ✅ **Hachage des mots de passe** (PBKDF2)
- ✅ **Isolation des données utilisateur**

---

## 🧪 Tests

```bash
# Exécuter tous les tests
dotnet test

# Résultat: 17 tests ✅
# - 7 BeerServiceTests
# - 10 FavoriteServiceTests
```

---

## 🛠️ Stack Technique

| Composant | Technologie |
|-----------|------------|
| **Framework** | .NET 9 / ASP.NET Core MVC |
| **Langage** | C# 13 |
| **Base de données** | SQLite avec EF Core 9 |
| **Authentification** | ASP.NET Core Identity |
| **Frontend** | Razor Templates (.cshtml) + Bootstrap 5 |
| **API** | RESTful avec Swagger/OpenAPI |
| **Tests** | xUnit |
| **CSS** | Bootstrap 5 + Custom CSS |

---

## 📝 Licence

Ce projet est à des fins éducatives.

**Développé:** Mars 2026
**Version:** 1.0.0
**Statut:** ✅ Production-Ready

---

**Prêt à explorer ?** 🍺 Lancez l'application et découvrez les bières !
