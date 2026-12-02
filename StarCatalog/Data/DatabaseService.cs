using SQLite;
using StarCatalog.Models;

namespace StarCatalog.Data;

public class DatabaseService
{
    public static DatabaseService Instance { get; } = new DatabaseService();
    private readonly SQLiteAsyncConnection database;

    public DatabaseService()
    {
        string databasePath = Path.Combine(
            FileSystem.AppDataDirectory,
            "StarCatalog.db3");

        database = new SQLiteAsyncConnection(databasePath);
    }

    public async Task InitializeAsync()
    {
        await database.CreateTableAsync<Star>();
        await database.CreateTableAsync<AstroObject>();
        await database.CreateTableAsync<Planet>();
        await database.CreateTableAsync<Moon>();
        await database.CreateTableAsync<Constellation>();
        await database.CreateTableAsync<ConstellationStar>();

        int starCount = await database.Table<Star>().CountAsync();
        int objectCount = await database.Table<AstroObject>().CountAsync();

        if (starCount == 0 && objectCount == 0)
            await AddSampleDataAsync();
    }

    private async Task AddSampleDataAsync()
    {
        // Stars
        Star sun = new Star
        {
            Name = "Sun",
            SystemId = "SOL",
            DistanceLy = 0,
            Type = "G-type main-sequence",
            SpectralClass = "G2V",
            Details = "The star at the center of the Solar System."
        };
        await database.InsertAsync(sun);

        Star alphaA = new Star
        {
            Name = "Alpha Centauri A",
            SystemId = "ALPHA-CENTAURI",
            DistanceLy = 4.37,
            Type = "G-type main-sequence",
            SpectralClass = "G2V",
            Details = "One of the two primary stars in the Alpha Centauri system."
        };
        await database.InsertAsync(alphaA);

        Star alphaB = new Star
        {
            Name = "Alpha Centauri B",
            SystemId = "ALPHA-CENTAURI",
            DistanceLy = 4.37,
            Type = "K-type main-sequence",
            SpectralClass = "K1V",
            Details = "The companion star to Alpha Centauri A."
        };
        await database.InsertAsync(alphaB);

        Star proxima = new Star
        {
            Name = "Proxima Centauri",
            SystemId = "ALPHA-CENTAURI",
            DistanceLy = 4.25,
            Type = "Red dwarf",
            SpectralClass = "M5.5V",
            Details = "The nearest known stellar neighbor to the Sun."
        };
        await database.InsertAsync(proxima);

        Star gliese887 = new Star
        {
            Name = "Gliese 887",
            SystemId = "GLIESE-887",
            DistanceLy = 10.7,
            Type = "Red dwarf",
            SpectralClass = "M1.5V",
            Details = "A nearby red dwarf star."
        };
        await database.InsertAsync(gliese887);

        Star struveA = new Star
        {
            Name = "Struve 2398 A",
            SystemId = "STRUVE-2398",
            DistanceLy = 11.5,
            Type = "Red dwarf",
            SpectralClass = "M3V",
            Details = "One component of the Struve 2398 binary system."
        };
        await database.InsertAsync(struveA);

        Star struveB = new Star
        {
            Name = "Struve 2398 B",
            SystemId = "STRUVE-2398",
            DistanceLy = 11.5,
            Type = "Red dwarf",
            SpectralClass = "M3V",
            Details = "One component of the Struve 2398 binary system."
        };
        await database.InsertAsync(struveB);

        Star hamal = new Star
        {
            Name = "Hamal",
            SystemId = "HAMAL",
            DistanceLy = 65.8,
            Type = "K-type giant",
            SpectralClass = "K2III",
            Details = "The brightest star in Aries."
        };
        await database.InsertAsync(hamal);

        Star sheratan = new Star
        {
            Name = "Sheratan",
            SystemId = "SHERATAN",
            DistanceLy = 59.6,
            Type = "A-type main-sequence",
            SpectralClass = "A5V",
            Details = "A prominent star in Aries."
        };
        await database.InsertAsync(sheratan);

        Star mesarthim = new Star
        {
            Name = "Mesarthim",
            SystemId = "MESARTHIM",
            DistanceLy = 164,
            Type = "A-type main-sequence",
            SpectralClass = "A1p",
            Details = "A multiple-star system in Aries."
        };
        await database.InsertAsync(mesarthim);

        Star botein = new Star
        {
            Name = "Botein",
            SystemId = "BOTEIN",
            DistanceLy = 170,
            Type = "K-type giant",
            SpectralClass = "K2III",
            Details = "A star in Aries."
        };
        await database.InsertAsync(botein);

        // Other astronomical objects (not stars, planets, or moons)
        await database.InsertAsync(new AstroObject
        {
            Name = "Sagittarius A*",
            Category = "Supermassive black hole",
            DistanceLy = 26000,
            Details = "The supermassive black hole at the center of the Milky Way."
        });

        await database.InsertAsync(new AstroObject
        {
            Name = "M87*",
            Category = "Supermassive black hole",
            DistanceLy = 53000000,
            Details = "The supermassive black hole at the center of the galaxy Messier 87."
        });

        await database.InsertAsync(new AstroObject
        {
            Name = "Cygnus X-1",
            Category = "Black hole",
            DistanceLy = 7200,
            Details = "A stellar-mass black hole in a binary system."
        });

        // Planets: the StarId field links each planet to its host star.
        List<Planet> planets = new()
        {
            new Planet { StarId = sun.StarId, Name = "Mercury", Type = "Terrestrial", DistanceFromStarAU = 0.39, Details = "The smallest planet in the Solar System." },
            new Planet { StarId = sun.StarId, Name = "Venus", Type = "Terrestrial", DistanceFromStarAU = 0.72, Details = "A terrestrial planet with a dense atmosphere." },
            new Planet { StarId = sun.StarId, Name = "Earth", Type = "Terrestrial", DistanceFromStarAU = 1.00, Details = "The third planet from the Sun." },
            new Planet { StarId = sun.StarId, Name = "Mars", Type = "Terrestrial", DistanceFromStarAU = 1.52, Details = "The fourth planet from the Sun." },
            new Planet { StarId = sun.StarId, Name = "Jupiter", Type = "Gas giant", DistanceFromStarAU = 5.20, Details = "The largest planet in the Solar System." },
            new Planet { StarId = sun.StarId, Name = "Saturn", Type = "Gas giant", DistanceFromStarAU = 9.58, Details = "A gas giant known for its ring system." },
            new Planet { StarId = sun.StarId, Name = "Uranus", Type = "Ice giant", DistanceFromStarAU = 19.2, Details = "An ice giant with an extreme axial tilt." },
            new Planet { StarId = sun.StarId, Name = "Neptune", Type = "Ice giant", DistanceFromStarAU = 30.1, Details = "The outermost recognized planet in the Solar System." },
            new Planet { StarId = proxima.StarId, Name = "Proxima b", Type = "Exoplanet", DistanceFromStarAU = 0.05, Details = "A confirmed exoplanet orbiting Proxima Centauri." },
            new Planet { StarId = gliese887.StarId, Name = "Gliese 887 b", Type = "Exoplanet", DistanceFromStarAU = 0.07, Details = "An exoplanet candidate/record for the Gliese 887 system; verify catalog status before treating as confirmed." },
            new Planet { StarId = gliese887.StarId, Name = "Gliese 887 c", Type = "Exoplanet", DistanceFromStarAU = 0.12, Details = "An exoplanet candidate/record for the Gliese 887 system; verify catalog status before treating as confirmed." }
        };

        foreach (Planet planet in planets)
            await database.InsertAsync(planet);

        // Retrieve the newly inserted planets so moons can link to their IDs.
        List<Planet> savedPlanets = await database.Table<Planet>().ToListAsync();
        Planet earth = savedPlanets.First(p => p.Name == "Earth");
        Planet mars = savedPlanets.First(p => p.Name == "Mars");
        Planet jupiter = savedPlanets.First(p => p.Name == "Jupiter");
        Planet saturn = savedPlanets.First(p => p.Name == "Saturn");

        List<Moon> moons = new()
        {
            new Moon { PlanetId = earth.PlanetId, Name = "Moon", Details = "Earth's natural satellite." },
            new Moon { PlanetId = mars.PlanetId, Name = "Phobos", Details = "The larger and closer moon of Mars." },
            new Moon { PlanetId = mars.PlanetId, Name = "Deimos", Details = "The smaller and more distant moon of Mars." },
            new Moon { PlanetId = jupiter.PlanetId, Name = "Io", Details = "A volcanically active moon of Jupiter." },
            new Moon { PlanetId = jupiter.PlanetId, Name = "Europa", Details = "An icy moon of Jupiter." },
            new Moon { PlanetId = jupiter.PlanetId, Name = "Ganymede", Details = "The largest moon in the Solar System." },
            new Moon { PlanetId = jupiter.PlanetId, Name = "Callisto", Details = "An ancient, heavily cratered moon of Jupiter." },
            new Moon { PlanetId = saturn.PlanetId, Name = "Titan", Details = "A large moon of Saturn with a thick atmosphere." },
            new Moon { PlanetId = saturn.PlanetId, Name = "Enceladus", Details = "An icy moon of Saturn." }
        };

        foreach (Moon moon in moons)
            await database.InsertAsync(moon);

        // Constellation and its member stars.
        Constellation aries = new Constellation
        {
            Name = "Aries",
            Description = "A zodiac constellation. The sample list includes several of its prominent stars."
        };
        await database.InsertAsync(aries);

        List<ConstellationStar> ariesStars = new()
        {
            new ConstellationStar { ConstellationId = aries.ConstellationId, StarId = hamal.StarId },
            new ConstellationStar { ConstellationId = aries.ConstellationId, StarId = sheratan.StarId },
            new ConstellationStar { ConstellationId = aries.ConstellationId, StarId = mesarthim.StarId },
            new ConstellationStar { ConstellationId = aries.ConstellationId, StarId = botein.StarId }
        };

        foreach (ConstellationStar member in ariesStars)
            await database.InsertAsync(member);
    }

    public Task<List<Star>> GetStarsAsync()
    {
        return database.Table<Star>().OrderBy(s => s.Name).ToListAsync();
    }

    public Task<List<AstroObject>> GetAstroObjectsAsync()
    {
        return database.Table<AstroObject>().OrderBy(o => o.Name).ToListAsync();
    }

    public Task<List<Planet>> GetPlanetsForStarAsync(int starId)
    {
        return database.Table<Planet>()
            .Where(p => p.StarId == starId)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    public Task<List<Moon>> GetMoonsForPlanetAsync(int planetId)
    {
        return database.Table<Moon>()
            .Where(m => m.PlanetId == planetId)
            .OrderBy(m => m.Name)
            .ToListAsync();
    }

    public async Task<List<Star>> GetStarsInSystemAsync(string systemId, int excludedStarId)
    {
        return await database.Table<Star>()
            .Where(s => s.SystemId == systemId && s.StarId != excludedStarId)
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<List<Star>> GetStarsInConstellationAsync(string constellationName)
    {
        Constellation? constellation = await database.Table<Constellation>()
            .Where(c => c.Name == constellationName)
            .FirstOrDefaultAsync();

        if (constellation == null)
            return new List<Star>();

        List<ConstellationStar> memberships = await database.Table<ConstellationStar>()
            .Where(cs => cs.ConstellationId == constellation.ConstellationId)
            .ToListAsync();

        List<Star> stars = new();

        foreach (ConstellationStar membership in memberships)
        {
            Star? star = await database.Table<Star>()
                .Where(s => s.StarId == membership.StarId)
                .FirstOrDefaultAsync();

            if (star != null)
                stars.Add(star);
        }

        return stars.OrderBy(s => s.Name).ToList();
    }

    public async Task<List<CatalogItem>> GetCatalogItemsAsync()
    {
        List<CatalogItem> items = new();

        List<Star> stars = await GetStarsAsync();
        List<AstroObject> objects = await GetAstroObjectsAsync();

        foreach (Star star in stars)
            items.Add(new CatalogItem { Star = star });

        foreach (AstroObject astroObject in objects)
            items.Add(new CatalogItem { AstroObject = astroObject });

        return items.OrderBy(item => item.Name).ToList();
    }
}
