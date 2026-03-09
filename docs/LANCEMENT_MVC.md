# 🍺 BeerApp - Lancement MVC

## ✅ Status

- ✅ **Architecture refactorisée en MVC classique**
- ✅ **Controllers: Home, Beers, Favorites, Account**
- ✅ **Views Razor .cshtml complètes**
- ✅ **API REST séparée (optionnelle)**
- ✅ **Authentification Identity intégrée**
- ✅ **SQLite local**
- ✅ **Compilé sans erreurs**

## 🚀 Démarrage Rapide MVC

### 1. Restaurer et Construire
```bash
cd BeerApp
dotnet restore
dotnet build
```

### 2. Créer la BD
```bash
cd BeerApp.Web
dotnet ef database update   # Crée beerapp.db
cd ..
```

### 3. Lancer l'App
```bash
cd BeerApp.Web
dotnet run
```

### 4. Accéder
- **App**: https://localhost:7001
- **Swagger API**: https://localhost:7001/swagger (optionnel)

## 📖 Navigation MVC

| Page           | URL                          | Authentification |
| -------------- | ---------------------------- | ---------------- |
| Accueil        | `/`                          | Non              |
| Bières         | `/beers`                     | Non              |
| Détails bière  | `/beers/detail/5`            | Non              |
| Mes Favoris    | `/favorites`                 | **OUI**          |
| Ajouter Favori | `/favorites/create?beerId=5` | **OUI**          |
| Détail Favori  | `/favorites/detail/1`        | **OUI**          |
| Éditer Favori  | `/favorites/edit/1`          | **OUI**          |
| Inscription    | `/account/register`          | Non              |
| Connexion      | `/account/login`             | Non              |
| Déconnexion    | `/account/logout`            | **OUI**          |

## 🔑 Controllers

### HomeController
- `GET /` → Index (accueil)

### BeersController
- `GET /beers` → Index (liste paginée)
- `GET /beers/detail/{id}` → Detail

### FavoritesController (Authorize)
- `GET /favorites` → Index (mes favoris)
- `GET /favorites/detail/{id}` → Detail (détail favori)
- `GET /favorites/create?beerId=x` → Create (formulaire)
- `POST /favorites/create` → Create (ajout)
- `GET /favorites/edit/{id}` → Edit (formulaire)
- `POST /favorites/edit/{id}` → Edit (mise à jour)
- `POST /favorites/delete/{id}` → Delete (suppression)

### AccountController
- `GET /account/register` → Register (formulaire)
- `POST /account/register` → Register (création compte)
- `GET /account/login` → Login (formulaire)
- `POST /account/login` → Login (connexion)
- `POST /account/logout` → Logout (déconnexion)

## 📊 API REST (Optionnelle)

L'API REST est toujours disponible :

- `GET /api/beers` → Liste des bières (JSON)
- `GET /api/beers/{id}` → Détail bière (JSON)
- `GET /api/favorites` → Mes favoris (JSON, auth)
- `POST /api/favorites` → Créer favori (JSON, auth)
- `PUT /api/favorites/{id}` → Modifier (JSON, auth)
- `DELETE /api/favorites/{id}` → Supprimer (JSON, auth)

## 🎨 Views & Layout

**_Layout.cshtml** (layout principal)
- Navbar avec logo
- Navigation responsive
- Messages (success/error)
- Footer

**Razor Syntax** utilisé :
```razor
<!-- Affiche une variable -->
<h1>@Model.Name</h1>

<!-- Condition -->
@if (User?.Identity?.IsAuthenticated)
{
    <p>Connecté</p>
}

<!-- Boucle -->
@foreach (var item in Model)
{
    <p>@item.Name</p>
}

<!-- Helper HTML -->
@Html.AntiForgeryToken() <!-- Protection CSRF -->
```

##

 🔐 Authentification & Sécurité

- **ASP.NET Core Identity** pour les comptes
- **Hash PBKDF2** pour les mots de passe
- **Attribut [Authorize]** pour protéger les pages
- **Token CSRF** sur tous les formulaires
- **Validation serveur** complète

## 🧪 Tests

```bash
dotnet test

# Résultat: 17 tests, tous passants
# - FavoriteServiceTests: 10
# - BeerServiceTests: 7
```

## 📝 Fichiers Importants

| Fichier                  | Rôle                                  |
| ------------------------ | ------------------------------------- |
| `Program.cs`             | Configuration MVC, Identity, Services |
| `_Layout.cshtml`         | Layout principal (navbar, footer)     |
| `appsettings.json`       | Configuration (BD, JWT, etc)          |
| `BeersController.cs`     | Logique affichage bières              |
| `FavoritesController.cs` | CRUD favoris (auth)                   |
| `AccountController.cs`   | Authentification                      |
| `BeerService.cs`         | Accès données bières                  |
| `FavoriteService.cs`     | Gestion favoris                       |

## ✨ Caractéristiques

✅ **CRUD Complet Favoris**
- Create: Ajouter bière en favori
- Read: Lister/afficher favoris
- Update: Modifier note et commentaire
- Delete: Supprimer favori

✅ **Authentification Sécurisée**
- Inscription avec validation password
- Connexion avec "Se souvenir de moi"
- Déconnexion propre
- Données utilisateur privées

✅ **Interface Responsive**
- Bootstrap 5
- Thème brasserie (ambre, brun, cuivre)
- Pagination des résultats
- Recherche et filtres

✅ **Architecture Propre**
- Séparation Controllers/Views/Models
- Services injection dépendances
- DTOs pour API/Transport
- Logging structuré

## 🐛 Troubleshooting

| Problème          | Solution                                     |
| ----------------- | -------------------------------------------- |
| Port déjà utilisé | `dotnet run --urls https://localhost:7002`   |
| BD corrompue      | `rm beerapp.db && dotnet ef database update` |
| Build error       | `dotnet clean && dotnet build`               |
| Pas de données    | Le seed s'exécute auto au démarrage          |

## 📚 Documentation Supplémentaire

- `README.md` - Documentation complète
- `ARCHITECTURE_MVC.md` - Explication architecture MVC
- `QUICK_START.md` - Démarrage 5 minutes

## 🎯 Prochaines Étapes

- Ajouter des images de bières
- Implémenter la recherche full-text
- Ajouter des reviews utilisateurs
- Intégrer une API de récherche de bières externes

---

**Prêt à développer ? `dotnet run` et c'est parti ! 🍺**
