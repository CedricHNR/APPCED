namespace BeerApp.Web.Data.Seed;

using BeerApp.Web.Models;
using Microsoft.EntityFrameworkCore;

public static class BeerDataSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        await context.Database.MigrateAsync();

        if (await context.Countries.AnyAsync())
            return;

        var belgium = new Country { Name = "Belgium", Code = "BE" };
        var germany = new Country { Name = "Germany", Code = "DE" };
        var czechia = new Country { Name = "Czech Republic", Code = "CZ" };
        var ireland = new Country { Name = "Ireland", Code = "IE" };
        var netherlands = new Country { Name = "Netherlands", Code = "NL" };
        var france = new Country { Name = "France", Code = "FR" };

        context.Countries.AddRange(belgium, germany, czechia, ireland, netherlands, france);
        await context.SaveChangesAsync();

        var ipa = new Style { Name = "IPA", Description = "India Pale Ale - Hoppy and aromatic" };
        var stout = new Style { Name = "Stout", Description = "Dark beer with roasted flavors" };
        var lager = new Style { Name = "Lager", Description = "Clean and crisp bottom-fermented beer" };
        var saison = new Style { Name = "Saison", Description = "Belgian farmhouse ale" };
        var lambic = new Style { Name = "Lambic", Description = "Belgian spontaneous fermentation beer" };
        var porter = new Style { Name = "Porter", Description = "Dark brown ale with complex flavors" };
        var pils = new Style { Name = "Pilsner", Description = "Light lager with noble hops" };
        var blonde = new Style { Name = "Blonde Ale", Description = "Light and approachable ale" };

        context.Styles.AddRange(ipa, stout, lager, saison, lambic, porter, pils, blonde);
        await context.SaveChangesAsync();

        var breweries = new List<Brewery>
        {
            new() { Name = "Rochefort Brewery", CountryId = belgium.Id, Description = "Historic Trappist monastery brewery", Website = "www.rochefort.be" },
            new() { Name = "Westvleteren", CountryId = belgium.Id, Description = "Westvleteren is produced by the monks of the Saint Sixtus Abbey", Website = "www.sixtusabdij.be" },
            new() { Name = "Schneider Weisse", CountryId = germany.Id, Description = "Munich-based wheat beer specialist", Website = "www.schneider-weisse.de" },
            new() { Name = "Pilsner Urquell", CountryId = czechia.Id, Description = "The original Pilsner brewery", Website = "www.pilsner-urquell.com" },
            new() { Name = "Guinness Brewery", CountryId = ireland.Id, Description = "St. James's Gate Brewery in Dublin", Website = "www.guinness.com" },
            new() { Name = "Trappistes Rochefort", CountryId = belgium.Id, Description = "Trappist monks brewing since 1595", Website = "www.rochefort.be" },
            new() { Name = "Heineken", CountryId = netherlands.Id, Description = "Dutch lager brewing since 1864", Website = "www.heineken.com" },
            new() { Name = "La Trappe", CountryId = netherlands.Id, Description = "Dutch Trappist brewery", Website = "www.latrabappist.nl" },
            new() { Name = "Chimay Brewery", CountryId = belgium.Id, Description = "Trappist brewery from Chimay", Website = "www.chimay.be" },
            new() { Name = "Orval", CountryId = belgium.Id, Description = "Trappist brewery from Orval", Website = "www.orval.be" }
        };

        context.Breweries.AddRange(breweries);
        await context.SaveChangesAsync();

        var beers = new List<Beer>
        {
            new()
            {
                Name = "Rochefort 10",
                BreweryId = breweries[0].Id,
                StyleId = stout.Id,
                ABV = 11.3m,
                IBU = 20,
                Description = "Dark Trappist ale with rich, complex flavors of dried fruits, chocolate and licorice",
                FoodPairing = "Beef stew, dark chocolate, aged cheeses",
                ServingTemperatureCelsius = 12
            },
            new()
            {
                Name = "Westvleteren 12",
                BreweryId = breweries[1].Id,
                StyleId = blonde.Id,
                ABV = 10.2m,
                IBU = 35,
                Description = "Considered one of the best beers in the world, with a Trappist secret recipe",
                FoodPairing = "Monk's favorite food, chocolate desserts",
                ServingTemperatureCelsius = 10
            },
            new()
            {
                Name = "Schneider Weisse Original",
                BreweryId = breweries[2].Id,
                StyleId = pils.Id,
                ABV = 5.4m,
                IBU = 18,
                Description = "Bavarian wheat beer with notes of banana and clove",
                FoodPairing = "Bavarian pretzels, light seafood",
                ServingTemperatureCelsius = 8
            },
            new()
            {
                Name = "Pilsner Urquell",
                BreweryId = breweries[3].Id,
                StyleId = pils.Id,
                ABV = 4.4m,
                IBU = 40,
                Description = "The original pilsner, brewed since 1842 with noble hops",
                FoodPairing = "Light appetizers, fish",
                ServingTemperatureCelsius = 7
            },
            new()
            {
                Name = "Guinness Draught",
                BreweryId = breweries[4].Id,
                StyleId = stout.Id,
                ABV = 4.2m,
                IBU = 45,
                Description = "The iconic Irish dry stout with a smooth head and rich body",
                FoodPairing = "Oysters, beef pie, chocolate",
                ServingTemperatureCelsius = 8
            },
            new()
            {
                Name = "Rochefort 8",
                BreweryId = breweries[5].Id,
                StyleId = porter.Id,
                ABV = 9.2m,
                IBU = 25,
                Description = "Brown Trappist ale with caramel and fruit notes",
                FoodPairing = "Lamb, mushrooms, nuts",
                ServingTemperatureCelsius = 12
            },
            new()
            {
                Name = "Heineken Lager",
                BreweryId = breweries[6].Id,
                StyleId = lager.Id,
                ABV = 5.0m,
                IBU = 21,
                Description = "Crisp Dutch lager with a balanced flavor profile",
                FoodPairing = "Light meals, seafood, salads",
                ServingTemperatureCelsius = 4
            },
            new()
            {
                Name = "La Trappe Tripel",
                BreweryId = breweries[7].Id,
                StyleId = blonde.Id,
                ABV = 8.0m,
                IBU = 30,
                Description = "Dutch Trappist ale with fruity esters and spice notes",
                FoodPairing = "Soft cheeses, fruit desserts",
                ServingTemperatureCelsius = 11
            },
            new()
            {
                Name = "Chimay Blue",
                BreweryId = breweries[8].Id,
                StyleId = stout.Id,
                ABV = 9.0m,
                IBU = 45,
                Description = "Strong Trappist ale aged in bottles for year-round enjoyment",
                FoodPairing = "Dark chocolate, aged beef",
                ServingTemperatureCelsius = 12
            },
            new()
            {
                Name = "Orval",
                BreweryId = breweries[9].Id,
                StyleId = ipa.Id,
                ABV = 6.2m,
                IBU = 51,
                Description = "Belgian Trappist ale with wild yeast and dry character",
                FoodPairing = "Grilled fish, bitter greens",
                ServingTemperatureCelsius = 10
            },
            new()
            {
                Name = "Leffe Blonde",
                BreweryId = breweries[8].Id,
                StyleId = blonde.Id,
                ABV = 6.6m,
                IBU = 30,
                Description = "Abbey ale with fruity and spicy characteristics",
                FoodPairing = "Fish, white meat, fruit tarts",
                ServingTemperatureCelsius = 9
            },
            new()
            {
                Name = "Duvel",
                BreweryId = breweries[0].Id,
                StyleId = blonde.Id,
                ABV = 8.5m,
                IBU = 35,
                Description = "Belgian strong pale ale with spicy and fruity notes",
                FoodPairing = "Asparagus, white fish, light cheeses",
                ServingTemperatureCelsius = 6
            }
        };

        context.Beers.AddRange(beers);
        await context.SaveChangesAsync();
    }
}
