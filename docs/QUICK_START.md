# Quick Start Guide - BeerApp

## ⚡ 5-Minute Setup

### 1. Ensure .NET 9 is installed
```bash
dotnet --version  # Should be 9.x.x or higher
```

### 2. Navigate to project directory
```bash
cd BeerApp
```

### 3. Restore packages
```bash
dotnet restore
```

### 4. Create database (automatic, but can be manual)
```bash
cd BeerApp.Web
dotnet ef database update
cd ..
```

### 5. Run the application
```bash
cd BeerApp.Web
dotnet run
```

### 6. Open in browser
Navigate to: **https://localhost:7001**

## 🌐 Access Points

| Service              | URL                            |
| -------------------- | ------------------------------ |
| **Application**      | https://localhost:7001         |
| **Swagger API Docs** | https://localhost:7001/swagger |
| **HTTP**             | http://localhost:5001          |

## 📊 Run Tests

```bash
# From project root
dotnet test
```

## 🔑 Test User Credentials

The database is pre-seeded with beer data. Create your own account by:
1. Clicking "Register" on the application
2. Entering email and password
3. Start adding beers to favorites!

## 🗄️ Reset Database

```bash
cd BeerApp.Web
rm beerapp.db           # Remove existing database
dotnet ef database update  # Recreate with fresh data
dotnet run              # Start application
```

## ⚠️ Common Issues

| Problem             | Solution                                     |
| ------------------- | -------------------------------------------- |
| Port already in use | `dotnet run --urls "https://localhost:7002"` |
| Database locked     | Remove `beerapp.db` and restart              |
| Package not found   | Run `dotnet restore`                         |
| No beer data        | Database is auto-seeded on first run         |

## 📚 Full Documentation

See **README.md** for complete documentation including:
- Project overview
- Full feature list
- Technology stack
- API documentation
- Authentication details
- Testing guide
- Troubleshooting
- Future improvements

---

**Ready to code?** Start the app and begin exploring beers! 🍺
