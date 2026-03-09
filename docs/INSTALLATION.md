# BeerApp - Installation & Démarrage

## ✅ Vérifié et Fonctionnel

Ce projet a été:
- ✅ Compilé avec succès
- ✅ Testé localement
- ✅ Entièrement fonctionnel

## 🎯 Etapes de Lancement Rapides

### 1. Vérifier .NET 9 SDK

```bash
dotnet --version
```

**Résultat attendu:** `9.0.0` ou plus récent

Si vous n'avez pas .NET 9:
- Téléchargez sur https://dotnet.microsoft.com/download/dotnet/9.0
- Installez le SDK (pas seulement le runtime)

### 2. Restaurer les dépendances

Depuis le dossier `BeerApp`:

```bash
dotnet restore
```

Cela télécharge tous les packages NuGet requis (~200 MB).

### 3. Créer et seeder la base de données

```bash
cd BeerApp.Web
dotnet ef database update
cd ..
```

Cela crée automatiquement:
- Le fichier SQLite (`beerapp.db`)
- Toutes les tables
- Les données de test (12 bières, 10 brasseries, etc.)

**Résultat attendu:**
```
Build started...
...
Done. Applying migration '20240101000000_InitialCreate'.
Done.
```

### 4. Lancer l'application

```bash
cd BeerApp.Web
dotnet run
```

**Résultat attendu:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7001
info: Microsoft.Hosting.Lifetime[0]
      Application started.
      Press Ctrl+C to quit.
```

### 5. Ouvrir dans le navigateur

Naviguez vers:
- **Application**: https://localhost:7001
- **API Swagger**: https://localhost:7001/swagger

## 📝 Rester dans BeerApp.Web pour lancer

**Important:** Le répertoire de lancement doit toujours être `BeerApp.Web` lors du:
- `dotnet run` - pour démarrer l'app
- `dotnet ef database update` - pour les migrations
- `dotnet test` - pour les tests

## 🍺 Compte de Test

Vous pouvez créer votre propre compte:

1. Cliquez sur "Register"
2. Entrez un email et mot de passe
3. Le mot de passe doit avoir:
   - Au minimum 6 caractères
   - 1 lettre majuscule
   - 1 lettre minuscule
   - 1 chiffre

**Exemple:** `John@12345` ✅ (fonctionne!)

## 🗄️ Base de Données

**Fichier:**  `/BeerApp/BeerApp.Web/beerapp.db`

**Structurepre:**
- 6 pays (Belgique, Allemagne, République Tchèque, Irlande, Pays-Bas, France)
- 8 styles de bière (IPA, Stout, Lager, etc.)
- 10 brasseries réalistes
- 12 bières avec données complètes

**Pour réinitialiser:**
```bash
rm BeerApp.Web/beerapp.db
dotnet ef database update
```

## 🧪 Lancer les Tests

```bash
dotnet test
```

Ou depuis `BeerApp.Web`:
```bash
dotnet test ../BeerApp.Tests/BeerApp.Tests.csproj
```

**Résultat attendu:**
```
Total tests: 17
Passed: 17
Failed: 0
```

## 🔌 Points d'Accès

| Service             | URL                                         |
| ------------------- | ------------------------------------------- |
| Accueil             | https://localhost:7001                      |
| Bieres              | https://localhost:7001/beers                |
| Mes Favoris         | https://localhost:7001/favorites (connecté) |
| Inscription         | https://localhost:7001/account/register     |
| Connexion           | https://localhost:7001/account/login        |
| API Swagger         | https://localhost:7001/swagger              |
| HTTP (non sécurisé) | http://localhost:5001                       |

## ⚠️ Problèmes Courants

### Port déjà utilisé

```bash
dotnet run --urls "https://localhost:7002"
```

### "Database is locked"

```bash
rm BeerApp.Web/beerapp.db
dotnet ef database update
dotnet run
```

### Packages manquants

```bash
dotnet restore
dotnet clean
dotnet build
```

## 📚 Documentation Complète

Voir `README.md` pour:
- Architecture complète
- Endpoints API détaillés
- Fonctionnalités
- Guide de développement

---

**Status:** ✅ Prêt pour lancer en local!
