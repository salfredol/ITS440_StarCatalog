using SQLite;
using StarCatalog.Models;

namespace StarCatalog.Data;

public class DatabaseService
{
    public static DatabaseService Instance { get; } = new DatabaseService();

    private readonly SQLiteAsyncConnection database;

    private const int SeedVersion = 5;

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
        await database.CreateTableAsync<SeedInfo>();
        await database.CreateTableAsync<UserAccount>();
        await database.CreateTableAsync<UserBookmark>();
        await database.CreateTableAsync<ActivityLog>();

        // Add IsAdmin column to existing databases if necessary.
        await EnsureColumnAsync(
            "UserAccount",
            "IsAdmin",
            "INTEGER NOT NULL DEFAULT 0");

        // Default seeded administrator
        UserAccount? admin = await database.Table<UserAccount>()
            .Where(u => u.Username == "admin")
            .FirstOrDefaultAsync();

        if (admin == null)
        {
            await database.InsertAsync(new UserAccount
            {
                Username = "admin",
                Password = "Password123!",
                DisplayName = "Administrator",
                IsAdmin = true
            });
        }
        else if (!admin.IsAdmin)
        {
            admin.IsAdmin = true;
            await database.UpdateAsync(admin);
        }

        // Add new columns to existing tables if necessary.
        await EnsureColumnAsync("Planet", "Mass", "REAL");
        await EnsureColumnAsync("Planet", "Atmosphere", "TEXT NOT NULL DEFAULT ''");
        await EnsureColumnAsync("Planet", "NumberOfMoons", "INTEGER");
        await EnsureColumnAsync("Planet", "ImageName", "TEXT NOT NULL DEFAULT ''");

        await EnsureColumnAsync("Moon", "Mass", "REAL");
        await EnsureColumnAsync("Moon", "OrbitalDistance", "REAL");
        await EnsureColumnAsync("Moon", "SurfaceGravity", "REAL");
        await EnsureColumnAsync("Moon", "Atmosphere", "TEXT NOT NULL DEFAULT ''");
        await EnsureColumnAsync("Moon", "ImageName", "TEXT NOT NULL DEFAULT ''");

        // Only update the sample data once for this seed version.
        SeedInfo? seed = await database.Table<SeedInfo>()
            .Where(s => s.Id == 1)
            .FirstOrDefaultAsync();

        if (seed == null || seed.Version < SeedVersion)
        {
            await AddSampleDataAsync();

            if (seed == null)
            {
                seed = new SeedInfo
                {
                    Id = 1,
                    Version = SeedVersion
                };

                await database.InsertAsync(seed);
            }
            else
            {
                seed.Version = SeedVersion;
                await database.UpdateAsync(seed);
            }
        }
    }

    private async Task EnsureColumnAsync(
        string tableName, string columnName, string columnType)
    {
        List<SQLiteColumnInfo> columns =
            await database.QueryAsync<SQLiteColumnInfo>(
                $"PRAGMA table_info('{tableName}')");

        bool exists = columns.Any(c => c.Name == columnName);

        if (!exists)
        {
            await database.ExecuteAsync(
                $"ALTER TABLE \"{tableName}\" ADD COLUMN \"{columnName}\" {columnType}");
        }
    }


    private async Task<Star> SaveStarAsync(
        string name,
        string systemId,
        double distance,
        string type,
        string spectralClass,
        string details,
        string constellation = "",
        string imageName = "")
    {
        Star? star = await database.Table<Star>()
            .Where(s => s.Name == name)
            .FirstOrDefaultAsync();

        if (star == null)
        {
            star = new Star
            {
                Name = name,
                SystemId = systemId,
                DistanceLy = distance,
                Type = type,
                SpectralClass = spectralClass,
                Details = details,
                ImageName = imageName
            };

            await database.InsertAsync(star);
        }
        else
        {
            star.SystemId = systemId;
            star.DistanceLy = distance;
            star.Type = type;
            star.SpectralClass = spectralClass;
            star.Details = details;
            star.ImageName = imageName;

            await database.UpdateAsync(star);
        }

        if (constellation != "")
        {
            await AddConstellationMembershipAsync(star, constellation);
        }

        return star;
    }


    // --------------------------------------------------
    // UPDATE OPERATIONS
    // --------------------------------------------------

    public async Task UpdateStarAsync(Star star)
    {
        await InitializeAsync();

        await database.UpdateAsync(star);
    }

    public async Task UpdateAstroObjectAsync(AstroObject astroObject)
    {
        await InitializeAsync();

        await database.UpdateAsync(astroObject);
    }

    public async Task UpdatePlanetAsync(Planet planet)
    {
        await InitializeAsync();
        await database.UpdateAsync(planet);
    }

    public async Task UpdateMoonAsync(Moon moon)
    {
        await InitializeAsync();
        await database.UpdateAsync(moon);
    }


    // --------------------------------------------------
    // CONSTELLATION MEMBERSHIP
    // --------------------------------------------------

    private async Task AddConstellationMembershipAsync(
        Star star, string constellationName)
    {
        Constellation? constellation =
            await database.Table<Constellation>()
                .Where(c => c.Name == constellationName)
                .FirstOrDefaultAsync();

        if (constellation == null)
        {
            constellation = new Constellation
            {
                Name = constellationName,
                Description = $"Notable stars in {constellationName}."
            };

            await database.InsertAsync(constellation);
        }

        ConstellationStar? membership =
            await database.Table<ConstellationStar>()
                .Where(cs =>
                    cs.ConstellationId == constellation.ConstellationId &&
                    cs.StarId == star.StarId)
                .FirstOrDefaultAsync();

        if (membership == null)
        {
            await database.InsertAsync(new ConstellationStar
            {
                ConstellationId = constellation.ConstellationId,
                StarId = star.StarId
            });
        }
    }

    private async Task AddConstellationStarsAsync(
        string constellation,
        params (string Name, double Distance, string Type, string Spectral)[] stars)
    {
        foreach (var item in stars)
        {
            await SaveStarAsync(
                item.Name,
                item.Name.ToUpperInvariant().Replace(" ", "-"),
                item.Distance,
                item.Type,
                item.Spectral,
                $"A notable star in {constellation}.",
                constellation);
        }
    }


    // --------------------------------------------------
    // SAVE OPERATIONS
    // --------------------------------------------------

    private async Task SavePlanetAsync(Star host, Planet planet)
    {
        planet.StarId = host.StarId;

        Planet? existing = await database.Table<Planet>()
            .Where(p => p.Name == planet.Name)
            .FirstOrDefaultAsync();

        if (existing == null)
        {
            await database.InsertAsync(planet);
        }
        else
        {
            planet.PlanetId = existing.PlanetId;
            await database.UpdateAsync(planet);
        }
    }

    private async Task SaveMoonAsync(Moon moon)
    {
        Moon? existing = await database.Table<Moon>()
            .Where(m => m.Name == moon.Name)
            .FirstOrDefaultAsync();

        if (existing == null)
        {
            await database.InsertAsync(moon);
        }
        else
        {
            moon.MoonId = existing.MoonId;
            await database.UpdateAsync(moon);
        }
    }

    private async Task SaveAstroObjectAsync(AstroObject astroObject)
    {
        AstroObject? existing = await database.Table<AstroObject>()
            .Where(o => o.Name == astroObject.Name)
            .FirstOrDefaultAsync();

        if (existing == null)
        {
            await database.InsertAsync(astroObject);
        }
        else
        {
            astroObject.ObjectId = existing.ObjectId;
            await database.UpdateAsync(astroObject);
        }
    }











    // --------------------------------------------------
    // KEEP AddSampleDataAsync() COLLAPSED, IT IS HUGE
    // UNLESS EDITING OR ADDING TO THE SAMPLE DB
    // --------------------------------------------------









    private async Task AddSampleDataAsync()
    {
        // --------------------------------------------------
        // EXISTING STARS
        // --------------------------------------------------

        Star sun = await SaveStarAsync(
            "Sun", "SOL", 0,
            "G-type main-sequence", "G2V",
            "The star at the center of the Solar System.", "", "thesun.jpg");

        Star alphaA = await SaveStarAsync(
            "Alpha Centauri A", "ALPHA-CENTAURI", 4.37,
            "G-type main-sequence", "G2V",
            "One of the two primary stars in the Alpha Centauri system.");

        Star alphaB = await SaveStarAsync(
            "Alpha Centauri B", "ALPHA-CENTAURI", 4.37,
            "K-type main-sequence", "K1V",
            "The companion star to Alpha Centauri A.");

        Star proxima = await SaveStarAsync(
            "Proxima Centauri", "ALPHA-CENTAURI", 4.25,
            "Red dwarf", "M5.5V",
            "The nearest known stellar neighbor to the Sun.");

        Star gliese887 = await SaveStarAsync(
            "Gliese 887", "GLIESE-887", 10.7,
            "Red dwarf", "M1.5V",
            "A nearby red dwarf with four confirmed planets.");

        await SaveStarAsync(
            "Struve 2398 A", "STRUVE-2398", 11.5,
            "Red dwarf", "M3V",
            "One component of the Struve 2398 binary system.");

        await SaveStarAsync(
            "Struve 2398 B", "STRUVE-2398", 11.5,
            "Red dwarf", "M3V",
            "One component of the Struve 2398 binary system.");

        // --------------------------------------------------
        // ZODIAC CONSTELLATION STARS
        // Existing Aries stars are updated and retained.
        // Distances are approximate light-years.
        // --------------------------------------------------

        await AddConstellationStarsAsync("Aries",
            ("Hamal", 65.8, "K-type giant", "K2III"),
            ("Sheratan", 59.6, "A-type main-sequence", "A5V"),
            ("Mesarthim", 164, "A-type main-sequence", "A1p"),
            ("Botein", 170, "K-type giant", "K2III"),
            ("41 Arietis", 165, "B-type main-sequence", "B8V"),
            ("35 Arietis", 340, "B-type main-sequence", "B3V"));

        await AddConstellationStarsAsync("Taurus",
            ("Aldebaran", 65.2, "K-type giant", "K5III"),
            ("Elnath", 134, "B-type giant", "B7III"),
            ("Alcyone", 440, "B-type giant", "B7III"),
            ("Atlas", 431, "B-type giant", "B8III"),
            ("Electra", 613, "B-type giant", "B6III"),
            ("Maia", 344, "B-type giant", "B8III"));

        await AddConstellationStarsAsync("Gemini",
            ("Pollux", 33.8, "K-type giant", "K0III"),
            ("Castor", 51, "Multiple star system", "A-type"),
            ("Alhena", 109, "A-type subgiant", "A1IV"),
            ("Wasat", 59, "F-type main-sequence", "F0IV"),
            ("Mebsuta", 840, "G-type supergiant", "G8Ib"),
            ("Tejat", 230, "M-type giant", "M3III"));

        await AddConstellationStarsAsync("Cancer",
            ("Tarf", 290, "K-type giant", "K4III"),
            ("Acubens", 174, "A-type main-sequence", "A5m"),
            ("Asellus Borealis", 158, "A-type giant", "A1IV"),
            ("Asellus Australis", 181, "K-type giant", "K0III"),
            ("Iota Cancri", 298, "Binary star system", "G-type"),
            ("Tegmine", 83, "Multiple star system", "F-type"));

        await AddConstellationStarsAsync("Leo",
            ("Regulus", 79, "B-type main-sequence", "B7V"),
            ("Denebola", 36, "A-type main-sequence", "A3V"),
            ("Algieba", 130, "Binary star system", "K-type"),
            ("Zosma", 58, "A-type main-sequence", "A4V"),
            ("Chertan", 165, "A-type main-sequence", "A2V"),
            ("Adhafera", 274, "F-type giant", "F0III"));

        await AddConstellationStarsAsync("Virgo",
            ("Spica", 250, "B-type binary system", "B1V"),
            ("Porrima", 38, "Binary star system", "F-type"),
            ("Vindemiatrix", 109, "G-type giant", "G8III"),
            ("Minelauva", 202, "M-type giant", "M3III"),
            ("Zaniah", 174, "Multiple star system", "A-type"),
            ("Heze", 73, "A-type main-sequence", "A3V"));

        await AddConstellationStarsAsync("Libra",
            ("Zubeneschamali", 185, "B-type main-sequence", "B8V"),
            ("Zubenelgenubi", 77, "Multiple star system", "A-type"),
            ("Brachium", 292, "M-type giant", "M3III"),
            ("Zubenelhakrabi", 466, "K-type giant", "K4III"),
            ("Iota Librae", 250, "Multiple star system", "B-type"),
            ("Sigma Librae", 288, "M-type giant", "M3III"));

        await AddConstellationStarsAsync("Scorpius",
            ("Antares", 550, "Red supergiant", "M1.5Iab"),
            ("Shaula", 570, "B-type subgiant", "B2IV"),
            ("Sargas", 300, "F-type giant", "F1II"),
            ("Dschubba", 400, "B-type subgiant", "B0.3IV"),
            ("Larawag", 470, "B-type main-sequence", "B2V"),
            ("Girtab", 460, "B-type main-sequence", "B1.5V"));

        await AddConstellationStarsAsync("Sagittarius",
            ("Kaus Australis", 143, "B-type giant", "B9.5III"),
            ("Nunki", 228, "B-type main-sequence", "B2.5V"),
            ("Ascella", 88, "Binary star system", "A-type"),
            ("Kaus Media", 306, "K-type giant", "K1III"),
            ("Kaus Borealis", 77, "K-type giant", "K0III"),
            ("Alnasl", 96, "K-type giant", "K1III"));

        await AddConstellationStarsAsync("Capricornus",
            ("Deneb Algedi", 39, "A-type giant", "A5m"),
            ("Dabih", 328, "Multiple star system", "G-type"),
            ("Nashira", 139, "G-type giant", "G8III"),
            ("Algedi", 690, "Multiple star system", "G-type"),
            ("Dorsum", 39, "G-type giant", "G8III"),
            ("Omega Capricorni", 1, "K-type giant", "K4III"));

        await AddConstellationStarsAsync("Aquarius",
            ("Sadalsuud", 540, "G-type supergiant", "G0Ib"),
            ("Sadalmelik", 520, "G-type supergiant", "G2Ib"),
            ("Skat", 160, "A-type main-sequence", "A3V"),
            ("Sadachbia", 160, "A-type main-sequence", "A0V"),
            ("Albali", 208, "A-type main-sequence", "A1V"),
            ("Ancha", 190, "G-type giant", "G2III"));

        await AddConstellationStarsAsync("Pisces",
            ("Alpherg", 294, "G-type giant", "G7III"),
            ("Alrescha", 139, "Binary star system", "A-type"),
            ("Fum al Samakah", 492, "B-type main-sequence", "B6V"),
            ("Gamma Piscium", 138, "G-type giant", "G9III"),
            ("Iota Piscium", 45, "F-type main-sequence", "F7V"),
            ("Omega Piscium", 106, "F-type main-sequence", "F4V"));

        // --------------------------------------------------
        // ADDITIONAL PLANET-HOSTING STARS
        // Some are associated with zodiac constellations.
        // Others are not part of the zodiac display.
        // --------------------------------------------------

        Star epsilonTauri = await SaveStarAsync(
            "Epsilon Tauri", "EPSILON-TAURI", 147,
            "K-type giant", "K0III",
            "A giant star in the Hyades cluster.", "Taurus");

        Star cancri55 = await SaveStarAsync(
            "55 Cancri", "55-CANCRI", 41,
            "G-type main-sequence", "G8V",
            "A nearby star with a well-known multi-planet system.", "Cancer");

        Star gliese436 = await SaveStarAsync(
            "Gliese 436", "GLIESE-436", 33,
            "Red dwarf", "M2.5V",
            "A nearby red dwarf with a Neptune-sized planet.", "Leo");

        Star k218 = await SaveStarAsync(
            "K2-18", "K2-18", 124,
            "Red dwarf", "M2.5V",
            "A red dwarf with a well-studied exoplanet.", "Leo");

        Star vir61 = await SaveStarAsync(
            "61 Virginis", "61-VIRGINIS", 27.8,
            "G-type main-sequence", "G5V",
            "A nearby Sun-like star with multiple planets.", "Virgo");

        Star vir70 = await SaveStarAsync(
            "70 Virginis", "70-VIRGINIS", 59,
            "G-type main-sequence", "G4V",
            "A Sun-like star with a known giant planet.", "Virgo");

        Star trappist = await SaveStarAsync(
            "TRAPPIST-1", "TRAPPIST-1", 40.7,
            "Ultracool red dwarf", "M8V",
            "A red dwarf with seven confirmed terrestrial-sized planets.", "Aquarius");

        Star pis54 = await SaveStarAsync(
            "54 Piscium", "54-PISCIUM", 36,
            "K-type main-sequence", "K0V",
            "A nearby star with a confirmed giant planet.", "Pisces");

        Star ross128 = await SaveStarAsync(
            "Ross 128", "ROSS-128", 11.0,
            "Red dwarf", "M4V",
            "A nearby red dwarf with a terrestrial-sized planet.", "Virgo");

        Star teegarden = await SaveStarAsync(
            "Teegarden's Star", "TEEGARDEN", 12.5,
            "Red dwarf", "M7V",
            "A nearby red dwarf with three confirmed planets.", "Aries");

        Star gj1061 = await SaveStarAsync(
            "GJ 1061", "GJ-1061", 12.0,
            "Red dwarf", "M5.5V",
            "A nearby red dwarf with three confirmed planets.");

        Star yzCeti = await SaveStarAsync(
            "YZ Ceti", "YZ-CETI", 12.1,
            "Red dwarf", "M4.5V",
            "A nearby red dwarf with confirmed terrestrial-sized planets.");

        Star wolf1061 = await SaveStarAsync(
            "Wolf 1061", "WOLF-1061", 14.0,
            "Red dwarf", "M3.5V",
            "A nearby red dwarf with three confirmed planets.");

        Star gj1002 = await SaveStarAsync(
            "GJ 1002", "GJ-1002", 15.8,
            "Red dwarf", "M5.5V",
            "A nearby red dwarf with two confirmed terrestrial-sized planets.");

        Star epsilonEridani = await SaveStarAsync(
            "Epsilon Eridani", "EPSILON-ERIDANI", 10.5,
            "K-type main-sequence", "K2V",
            "A nearby young star with a confirmed giant planet.");

        Star gj15a = await SaveStarAsync(
            "GJ 15 A", "GJ-15", 11.6,
            "Red dwarf", "M1V",
            "A nearby red dwarf with a confirmed planet.");

        await SaveStarAsync(
            "Barnard's Star", "BARNARDS-STAR", 6.0,
            "Red dwarf", "M4V",
            "One of the closest stars to the Sun.");

        await SaveStarAsync(
            "Tau Ceti", "TAU-CETI", 11.8,
            "G-type main-sequence", "G8V",
            "A nearby Sun-like star. Its reported planets have disputed status.");

        Star gj876 = await SaveStarAsync(
            "GJ 876", "GJ-876", 15.2,
            "Red dwarf", "M4V",
            "A red dwarf with a well-known multi-planet system.", "Aquarius");

        // --------------------------------------------------
        // SOLAR SYSTEM PLANETS
        // Mass is measured in Earth masses.
        // Distance is measured in AU.
        // --------------------------------------------------

        await SavePlanetAsync(sun, new Planet
        {
            Name = "Mercury",
            Type = "Terrestrial",
            DistanceFromStarAU = 0.39,
            Mass = 0.055,
            Atmosphere = "Extremely thin exosphere.",
            NumberOfMoons = 0,
            Details = "The smallest planet in the Solar System.",
            ImageName = "mercury.jpg"
        });

        await SavePlanetAsync(sun, new Planet
        {
            Name = "Venus",
            Type = "Terrestrial",
            DistanceFromStarAU = 0.72,
            Mass = 0.815,
            Atmosphere = "Very dense carbon dioxide atmosphere.",
            NumberOfMoons = 0,
            Details = "A terrestrial planet with an extremely hot surface.",
            ImageName = "venus.jpg"
        });

        await SavePlanetAsync(sun, new Planet
        {
            Name = "Earth",
            Type = "Terrestrial",
            DistanceFromStarAU = 1.00,
            Mass = 1.0,
            Atmosphere = "Primarily nitrogen and oxygen.",
            NumberOfMoons = 1,
            Details = "The third planet from the Sun and the only known planet to support life.",
            ImageName = "earth.jpg"
        });

        await SavePlanetAsync(sun, new Planet
        {
            Name = "Mars",
            Type = "Terrestrial",
            DistanceFromStarAU = 1.52,
            Mass = 0.107,
            Atmosphere = "Thin carbon dioxide atmosphere.",
            NumberOfMoons = 2,
            Details = "The fourth planet from the Sun.",
            ImageName = "mars.jpg"
        });

        await SavePlanetAsync(sun, new Planet
        {
            Name = "Jupiter",
            Type = "Gas giant",
            DistanceFromStarAU = 5.20,
            Mass = 317.8,
            Atmosphere = "Primarily hydrogen and helium.",
            Details = "The largest planet in the Solar System.",
            ImageName = "jupiter.jpg"
        });

        await SavePlanetAsync(sun, new Planet
        {
            Name = "Saturn",
            Type = "Gas giant",
            DistanceFromStarAU = 9.58,
            Mass = 95.2,
            Atmosphere = "Primarily hydrogen and helium.",
            Details = "A gas giant known for its prominent ring system.",
            ImageName = "saturn.jpg"
        });

        await SavePlanetAsync(sun, new Planet
        {
            Name = "Uranus",
            Type = "Ice giant",
            DistanceFromStarAU = 19.2,
            Mass = 14.5,
            Atmosphere = "Hydrogen, helium, and methane.",
            Details = "An ice giant with an extreme axial tilt.",
            ImageName = "uranus.jpg"
        });

        await SavePlanetAsync(sun, new Planet
        {
            Name = "Neptune",
            Type = "Ice giant",
            DistanceFromStarAU = 30.1,
            Mass = 17.1,
            Atmosphere = "Hydrogen, helium, and methane.",
            Details = "The outermost recognized planet in the Solar System.",
            ImageName = "neptune.jpg"
        });

        await SavePlanetAsync(sun, new Planet
        {
            Name = "Pluto",
            Type = "Dwarf Planet",
            DistanceFromStarAU = 39.5,
            Mass = 0.0022,
            Atmosphere = "Mostly nitrogen, with small amounts of methane, carbon monoxide, and hydrocarbons.",
            Details = "No longer designated a planet by NASA, rather a dwarf planet. " +
                      "Has a feature on its surface that resembles a heart.",
            ImageName = "pluto.jpg"
        });


        // --------------------------------------------------
        // CONFIRMED EXOPLANETS
        // Unknown measurements are left null.
        // --------------------------------------------------

        await SavePlanetAsync(proxima, new Planet
        {
            Name = "Proxima b",
            Type = "Terrestrial",
            DistanceFromStarAU = 0.0485,
            Mass = 1.27,
            Details = "A confirmed planet orbiting Proxima Centauri. It receives a level of stellar energy comparable to Earth."
        });

        // GJ 887: b, c, d, and e are listed as confirmed.
        await SavePlanetAsync(gliese887, new Planet
        {
            Name = "GJ 887 b",
            Type = "Super-Earth",
            DistanceFromStarAU = 0.0683,
            Mass = 3.9,
            Details = "A confirmed planet orbiting the nearby red dwarf GJ 887."
        });

        await SavePlanetAsync(gliese887, new Planet
        {
            Name = "GJ 887 c",
            Type = "Neptune-like",
            DistanceFromStarAU = 0.121,
            Mass = 6.5,
            Details = "A confirmed planet orbiting GJ 887."
        });

        await SavePlanetAsync(gliese887, new Planet
        {
            Name = "GJ 887 d",
            Type = "Neptune-like",
            DistanceFromStarAU = 0.212,
            Mass = 6.1,
            Details = "A confirmed planet orbiting GJ 887."
        });

        await SavePlanetAsync(gliese887, new Planet
        {
            Name = "GJ 887 e",
            Type = "Terrestrial",
            DistanceFromStarAU = 0.0417,
            Mass = 1.46,
            Details = "A confirmed planet orbiting GJ 887."
        });

        // Epsilon Eridani
        await SavePlanetAsync(epsilonEridani, new Planet
        {
            Name = "Epsilon Eridani b",
            Type = "Gas giant",
            DistanceFromStarAU = 3.53,
            Mass = 318,
            Details = "A confirmed giant planet orbiting the nearby star Epsilon Eridani."
        });

        // Ross 128
        await SavePlanetAsync(ross128, new Planet
        {
            Name = "Ross 128 b",
            Type = "Terrestrial",
            DistanceFromStarAU = 0.0496,
            Mass = 1.4,
            Details = "A confirmed terrestrial-sized planet orbiting Ross 128."
        });

        // Teegarden's Star
        await SavePlanetAsync(teegarden, new Planet
        {
            Name = "Teegarden's Star b",
            Type = "Terrestrial",
            DistanceFromStarAU = 0.0259,
            Mass = 1.16,
            Details = "A confirmed terrestrial-sized planet."
        });

        await SavePlanetAsync(teegarden, new Planet
        {
            Name = "Teegarden's Star c",
            Type = "Terrestrial",
            DistanceFromStarAU = 0.0455,
            Mass = 1.05,
            Details = "A confirmed terrestrial-sized planet."
        });

        await SavePlanetAsync(teegarden, new Planet
        {
            Name = "Teegarden's Star d",
            Type = "Terrestrial",
            DistanceFromStarAU = 0.0791,
            Mass = 0.82,
            Details = "A confirmed terrestrial-sized planet."
        });

        // GJ 1061
        await SavePlanetAsync(gj1061, new Planet
        {
            Name = "GJ 1061 b",
            Type = "Terrestrial",
            DistanceFromStarAU = 0.021,
            Mass = 1.11,
            Details = "A confirmed small planet orbiting GJ 1061."
        });

        await SavePlanetAsync(gj1061, new Planet
        {
            Name = "GJ 1061 c",
            Type = "Terrestrial",
            DistanceFromStarAU = 0.034,
            Mass = 1.81,
            Details = "A confirmed small planet orbiting GJ 1061."
        });

        await SavePlanetAsync(gj1061, new Planet
        {
            Name = "GJ 1061 d",
            Type = "Terrestrial",
            DistanceFromStarAU = 0.054,
            Mass = 1.67,
            Details = "A confirmed small planet orbiting GJ 1061."
        });

        // YZ Ceti
        await SavePlanetAsync(yzCeti, new Planet
        {
            Name = "YZ Ceti b",
            Type = "Terrestrial",
            DistanceFromStarAU = 0.016,
            Details = "A confirmed small planet orbiting YZ Ceti."
        });

        await SavePlanetAsync(yzCeti, new Planet
        {
            Name = "YZ Ceti c",
            Type = "Terrestrial",
            DistanceFromStarAU = 0.021,
            Details = "A confirmed small planet orbiting YZ Ceti."
        });

        await SavePlanetAsync(yzCeti, new Planet
        {
            Name = "YZ Ceti d",
            Type = "Terrestrial",
            DistanceFromStarAU = 0.028,
            Details = "A confirmed small planet orbiting YZ Ceti."
        });

        // Wolf 1061
        await SavePlanetAsync(wolf1061, new Planet
        {
            Name = "Wolf 1061 b",
            Type = "Terrestrial",
            DistanceFromStarAU = 0.037,
            Mass = 1.91,
            Details = "A confirmed planet orbiting Wolf 1061."
        });

        await SavePlanetAsync(wolf1061, new Planet
        {
            Name = "Wolf 1061 c",
            Type = "Super-Earth",
            DistanceFromStarAU = 0.089,
            Mass = 3.41,
            Details = "A confirmed planet orbiting Wolf 1061."
        });

        await SavePlanetAsync(wolf1061, new Planet
        {
            Name = "Wolf 1061 d",
            Type = "Neptune-like",
            DistanceFromStarAU = 0.47,
            Mass = 7.7,
            Details = "A confirmed planet orbiting Wolf 1061."
        });

        // GJ 1002
        await SavePlanetAsync(gj1002, new Planet
        {
            Name = "GJ 1002 b",
            Type = "Terrestrial",
            DistanceFromStarAU = 0.0457,
            Mass = 1.08,
            Details = "A confirmed terrestrial-sized planet orbiting GJ 1002."
        });

        await SavePlanetAsync(gj1002, new Planet
        {
            Name = "GJ 1002 c",
            Type = "Terrestrial",
            DistanceFromStarAU = 0.0738,
            Mass = 1.36,
            Details = "A confirmed terrestrial-sized planet orbiting GJ 1002."
        });

        // GJ 876
        await SavePlanetAsync(gj876, new Planet
        {
            Name = "GJ 876 b",
            Type = "Gas giant",
            DistanceFromStarAU = 0.208,
            Mass = 723,
            Details = "A large gas giant in the GJ 876 system."
        });

        await SavePlanetAsync(gj876, new Planet
        {
            Name = "GJ 876 c",
            Type = "Gas giant",
            DistanceFromStarAU = 0.13,
            Mass = 226,
            Details = "A gas giant orbiting GJ 876."
        });

        await SavePlanetAsync(gj876, new Planet
        {
            Name = "GJ 876 d",
            Type = "Super-Earth",
            DistanceFromStarAU = 0.02,
            Mass = 6.8,
            Details = "A small planet orbiting close to GJ 876."
        });

        await SavePlanetAsync(gj876, new Planet
        {
            Name = "GJ 876 e",
            Type = "Neptune-like",
            DistanceFromStarAU = 0.33,
            Mass = 14.6,
            Details = "A confirmed planet in the GJ 876 system."
        });

        // GJ 15 A
        await SavePlanetAsync(gj15a, new Planet
        {
            Name = "GJ 15 A b",
            Type = "Super-Earth",
            DistanceFromStarAU = 0.072,
            Mass = 3.0,
            Details = "A confirmed planet orbiting the nearby star GJ 15 A."
        });

        // Epsilon Tauri
        await SavePlanetAsync(epsilonTauri, new Planet
        {
            Name = "Epsilon Tauri b",
            Type = "Gas giant",
            DistanceFromStarAU = 1.93,
            Details = "A giant planet orbiting a star in the Hyades cluster."
        });

        // Pollux
        Star pollux = await database.Table<Star>()
            .Where(s => s.Name == "Pollux")
            .FirstAsync();

        await SavePlanetAsync(pollux, new Planet
        {
            Name = "Pollux b",
            Type = "Gas giant",
            DistanceFromStarAU = 1.69,
            Details = "A giant planet orbiting the bright star Pollux."
        });

        // 55 Cancri
        await SavePlanetAsync(cancri55, new Planet
        {
            Name = "55 Cancri b",
            Type = "Gas giant",
            DistanceFromStarAU = 0.11,
            Details = "A confirmed giant planet in the 55 Cancri system."
        });

        await SavePlanetAsync(cancri55, new Planet
        {
            Name = "55 Cancri c",
            Type = "Gas giant",
            DistanceFromStarAU = 0.24,
            Details = "A confirmed giant planet in the 55 Cancri system."
        });

        await SavePlanetAsync(cancri55, new Planet
        {
            Name = "55 Cancri d",
            Type = "Gas giant",
            DistanceFromStarAU = 5.77,
            Details = "A distant giant planet in the 55 Cancri system."
        });

        await SavePlanetAsync(cancri55, new Planet
        {
            Name = "55 Cancri e",
            Type = "Super-Earth",
            DistanceFromStarAU = 0.016,
            Details = "A very hot super-Earth orbiting extremely close to its star."
        });

        await SavePlanetAsync(cancri55, new Planet
        {
            Name = "55 Cancri f",
            Type = "Gas giant",
            DistanceFromStarAU = 0.78,
            Details = "A confirmed planet in the 55 Cancri system."
        });

        // Gliese 436
        await SavePlanetAsync(gliese436, new Planet
        {
            Name = "Gliese 436 b",
            Type = "Neptune-like",
            DistanceFromStarAU = 0.0287,
            Details = "A Neptune-sized planet known for its unusual hot, dense atmosphere."
        });

        // K2-18
        await SavePlanetAsync(k218, new Planet
        {
            Name = "K2-18 b",
            Type = "Sub-Neptune",
            DistanceFromStarAU = 0.143,
            Details = "A planet studied extensively for its atmosphere. Its potential habitability remains uncertain."
        });

        // 61 Virginis
        await SavePlanetAsync(vir61, new Planet
        {
            Name = "61 Virginis b",
            Type = "Super-Earth",
            DistanceFromStarAU = 0.05,
            Mass = 5.1,
            Details = "A confirmed planet in the 61 Virginis system."
        });

        await SavePlanetAsync(vir61, new Planet
        {
            Name = "61 Virginis c",
            Type = "Neptune-like",
            DistanceFromStarAU = 0.22,
            Mass = 18.2,
            Details = "A confirmed planet in the 61 Virginis system."
        });

        await SavePlanetAsync(vir61, new Planet
        {
            Name = "61 Virginis d",
            Type = "Neptune-like",
            DistanceFromStarAU = 0.48,
            Mass = 22.9,
            Details = "A confirmed planet in the 61 Virginis system."
        });

        // 70 Virginis
        await SavePlanetAsync(vir70, new Planet
        {
            Name = "70 Virginis b",
            Type = "Gas giant",
            DistanceFromStarAU = 0.48,
            Details = "A giant planet discovered orbiting 70 Virginis."
        });

        // TRAPPIST-1
        await SavePlanetAsync(trappist, new Planet
        {
            Name = "TRAPPIST-1 b",
            Type = "Terrestrial",
            DistanceFromStarAU = 0.011,
            Mass = 1.37,
            Details = "The innermost known planet in the TRAPPIST-1 system."
        });

        await SavePlanetAsync(trappist, new Planet
        {
            Name = "TRAPPIST-1 c",
            Type = "Terrestrial",
            DistanceFromStarAU = 0.015,
            Mass = 1.31,
            Details = "A terrestrial-sized planet in the TRAPPIST-1 system."
        });

        await SavePlanetAsync(trappist, new Planet
        {
            Name = "TRAPPIST-1 d",
            Type = "Terrestrial",
            DistanceFromStarAU = 0.021,
            Mass = 0.39,
            Details = "A terrestrial-sized planet in the TRAPPIST-1 system."
        });

        await SavePlanetAsync(trappist, new Planet
        {
            Name = "TRAPPIST-1 e",
            Type = "Terrestrial",
            DistanceFromStarAU = 0.029,
            Mass = 0.69,
            Details = "A terrestrial-sized planet in the TRAPPIST-1 system."
        });

        await SavePlanetAsync(trappist, new Planet
        {
            Name = "TRAPPIST-1 f",
            Type = "Terrestrial",
            DistanceFromStarAU = 0.038,
            Mass = 1.04,
            Details = "A terrestrial-sized planet in the TRAPPIST-1 system."
        });

        await SavePlanetAsync(trappist, new Planet
        {
            Name = "TRAPPIST-1 g",
            Type = "Terrestrial",
            DistanceFromStarAU = 0.047,
            Mass = 1.32,
            Details = "A terrestrial-sized planet in the TRAPPIST-1 system."
        });

        await SavePlanetAsync(trappist, new Planet
        {
            Name = "TRAPPIST-1 h",
            Type = "Terrestrial",
            DistanceFromStarAU = 0.062,
            Mass = 0.33,
            Details = "The outermost known planet in the TRAPPIST-1 system."
        });

        // 54 Piscium
        await SavePlanetAsync(pis54, new Planet
        {
            Name = "54 Piscium b",
            Type = "Gas giant",
            DistanceFromStarAU = 0.28,
            Details = "A confirmed giant planet orbiting 54 Piscium."
        });

        // --------------------------------------------------
        // EXISTING UNIQUE MOONS
        // Mass is measured in Earth's Moon masses.
        // Orbital distance is measured in kilometers.
        // --------------------------------------------------

        Planet earth = await database.Table<Planet>()
            .Where(p => p.Name == "Earth")
            .FirstAsync();

        Planet mars = await database.Table<Planet>()
            .Where(p => p.Name == "Mars")
            .FirstAsync();

        Planet jupiter = await database.Table<Planet>()
            .Where(p => p.Name == "Jupiter")
            .FirstAsync();

        Planet saturn = await database.Table<Planet>()
            .Where(p => p.Name == "Saturn")
            .FirstAsync();

        await SaveMoonAsync(new Moon
        {
            PlanetId = earth.PlanetId,
            Name = "Moon",
            Mass = 1,
            OrbitalDistance = 384400,
            SurfaceGravity = 1.62,
            Details = "Earth's natural satellite.",
            ImageName = "themoon.jpg"
        });

        await SaveMoonAsync(new Moon
        {
            PlanetId = mars.PlanetId,
            Name = "Phobos",
            Mass = 0.000000017,
            OrbitalDistance = 9376,
            SurfaceGravity = 0.0057,
            Details = "The larger and closer moon of Mars.",
            ImageName = "phobos.jpg"
        });

        await SaveMoonAsync(new Moon
        {
            PlanetId = mars.PlanetId,
            Name = "Deimos",
            Mass = 0.000000002,
            OrbitalDistance = 23463,
            SurfaceGravity = 0.003,
            Details = "The smaller and more distant moon of Mars.",
            ImageName = "deimos.jpg"
        });

        await SaveMoonAsync(new Moon
        {
            PlanetId = jupiter.PlanetId,
            Name = "Io",
            Mass = 1.21,
            OrbitalDistance = 421700,
            SurfaceGravity = 1.80,
            Details = "A volcanically active moon of Jupiter.",
            ImageName = "io.jpg"
        });

        await SaveMoonAsync(new Moon
        {
            PlanetId = jupiter.PlanetId,
            Name = "Europa",
            Mass = 0.008,
            OrbitalDistance = 671100,
            SurfaceGravity = 1.31,
            Details = "An icy moon of Jupiter with a subsurface ocean.",
            ImageName = "europa.jpg"
        });

        await SaveMoonAsync(new Moon
        {
            PlanetId = jupiter.PlanetId,
            Name = "Ganymede",
            Mass = 2.02,
            OrbitalDistance = 1070400,
            SurfaceGravity = 1.43,
            Details = "The largest moon in the Solar System.",
            ImageName = "ganymede.jpg"
        });

        await SaveMoonAsync(new Moon
        {
            PlanetId = jupiter.PlanetId,
            Name = "Callisto",
            Mass = 1.46,
            OrbitalDistance = 1882700,
            SurfaceGravity = 1.24,
            Details = "An ancient, heavily cratered moon of Jupiter.",
            ImageName = "callisto.jpg"
        });

        await SaveMoonAsync(new Moon
        {
            PlanetId = saturn.PlanetId,
            Name = "Titan",
            Mass = 1.83,
            OrbitalDistance = 1221870,
            SurfaceGravity = 1.35,
            Atmosphere = "Dense nitrogen atmosphere with methane.",
            Details = "A large moon of Saturn with lakes and rivers of liquid hydrocarbons.",
            ImageName = "titan.jpg"
        });

        await SaveMoonAsync(new Moon
        {
            PlanetId = saturn.PlanetId,
            Name = "Enceladus",
            Mass = 0.00018,
            OrbitalDistance = 237948,
            SurfaceGravity = 0.113,
            Details = "An icy moon of Saturn known for water-rich plumes.",
            ImageName = "enceladus.jpg"
        });

        // --------------------------------------------------
        // OTHER ASTRONOMICAL OBJECTS
        // Existing three are retained and updated.
        // --------------------------------------------------

        await SaveAstroObjectAsync(new AstroObject
        {
            Name = "Sagittarius A*",
            Category = "Supermassive black hole",
            DistanceLy = 26000,
            Details = "The supermassive black hole at the center of the Milky Way."
        });

        await SaveAstroObjectAsync(new AstroObject
        {
            Name = "M87*",
            Category = "Supermassive black hole",
            DistanceLy = 53000000,
            Details = "The supermassive black hole at the center of galaxy Messier 87.",
            ImageName = "black_hole.jpg"
        });

        await SaveAstroObjectAsync(new AstroObject
        {
            Name = "Cygnus X-1",
            Category = "Black hole",
            DistanceLy = 7200,
            Details = "A stellar-mass black hole in a binary system."
        });

        await SaveAstroObjectAsync(new AstroObject
        {
            Name = "Crab Pulsar",
            Category = "Pulsar / neutron star",
            DistanceLy = 6500,
            Details = "A rapidly rotating neutron star at the center of the Crab Nebula."
        });

        await SaveAstroObjectAsync(new AstroObject
        {
            Name = "PSO J318.5-22",
            Category = "Free-floating planetary-mass object",
            DistanceLy = 80,
            Details = "A young planetary-mass object that does not orbit a star."
        });

        await SaveAstroObjectAsync(new AstroObject
        {
            Name = "3C 273",
            Category = "Quasar",
            DistanceLy = 1900000000,
            Details = "One of the first quasars identified and one of the brightest known."
        });

        await SaveAstroObjectAsync(new AstroObject
        {
            Name = "TON 618",
            Category = "Quasar",
            DistanceLy = 10400000000,
            Details = "An extremely luminous quasar associated with an exceptionally massive black hole."
        });
    }

    // --------------------------------------------------
    // EXISTING DATABASE METHODS
    // --------------------------------------------------

    public Task<List<Star>> GetStarsAsync()
    {
        return database.Table<Star>()
            .OrderBy(s => s.Name)
            .ToListAsync();
    }
    public async Task<List<Planet>> GetAllPlanetsAsync()
    {
        return await database.Table<Planet>().ToListAsync();
    }

    public Task<List<AstroObject>> GetAstroObjectsAsync()
    {
        return database.Table<AstroObject>()
            .OrderBy(o => o.Name)
            .ToListAsync();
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

    public async Task<List<Star>> GetStarsInSystemAsync(
        string systemId, int excludedStarId)
    {
        return await database.Table<Star>()
            .Where(s => s.SystemId == systemId && s.StarId != excludedStarId)
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<List<Star>> GetStarsInConstellationAsync(
        string constellationName)
    {
        Constellation? constellation =
            await database.Table<Constellation>()
                .Where(c => c.Name == constellationName)
                .FirstOrDefaultAsync();

        if (constellation == null)
            return new List<Star>();

        List<ConstellationStar> memberships =
            await database.Table<ConstellationStar>()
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
    public async Task<List<Constellation>> GetAllConstellationsAsync()
    {
        return await database.Table<Constellation>().ToListAsync();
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

    //================================================================
    //                         ADD OPERATIONS 
    //================================================================

    public async Task AddStarAsync(Star star)
    {
        await InitializeAsync();
        await database.InsertAsync(star);
    }

    public async Task AddAstroObjectAsync(AstroObject astroObject)
    {
        await InitializeAsync();
        await database.InsertAsync(astroObject);
    }

    public async Task AddPlanetAsync(Planet planet)
    {
        await InitializeAsync();
        await database.InsertAsync(planet);
    }

    public async Task AddMoonAsync(Moon moon)
    {
        await InitializeAsync();
        await database.InsertAsync(moon);
    }

    //================================================================
    //                         USER OPERATIONS 
    //================================================================

    //Ensure Username and Password match an existing user
    public async Task<UserAccount?> ValidateUserAsync(string username, string password)
    {
        await InitializeAsync();
        return await database.Table<UserAccount>()
            .Where(u => u.Username == username && u.Password == password)
            .FirstOrDefaultAsync();
    }

    //Registering new user accounts
    public async Task<bool> RegisterUserAsync(string username, string password, string displayName)
    {
        await InitializeAsync();
        UserAccount? existing = await database.Table<UserAccount>()
            .Where(u => u.Username == username)
            .FirstOrDefaultAsync();

        if (existing != null)
            return false;

        await database.InsertAsync(new UserAccount
        {
            Username = username,
            Password = password,
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? username : displayName
        });

        return true;
    }

    //Retrieve users
    public async Task<List<UserAccount>> GetAllUsersAsync()
    {
        await InitializeAsync();
        return await database.Table<UserAccount>()
            .OrderBy(u => u.Username)
            .ToListAsync();
    }

    // Update User Password
    public async Task UpdateUserPasswordAsync(int userId, string newPassword)
    {
        await InitializeAsync();
        UserAccount? user = await database.Table<UserAccount>()
            .Where(u => u.UserId == userId)
            .FirstOrDefaultAsync();

        if (user != null)
        {
            user.Password = newPassword;
            await database.UpdateAsync(user);
        }
    }

    //Delete User
    public async Task<bool> DeleteUserAsync(int userId)
    {
        await InitializeAsync();

        UserAccount? user = await database.Table<UserAccount>()
            .Where(u => u.UserId == userId)
            .FirstOrDefaultAsync();

        if (user == null)
            return false;

        // Prevent deleting the permanent admin account
        if (user.Username.Equals("admin", StringComparison.OrdinalIgnoreCase))
            return false;

        // Prevent deleting the last remaining administrator
        if (user.IsAdmin)
        {
            int adminCount = await database.Table<UserAccount>()
                .Where(u => u.IsAdmin)
                .CountAsync();

            if (adminCount <= 1)
                return false;
        }

        await database.DeleteAsync<UserAccount>(userId);
        return true;
    }
    //================================================================
    //                         DELETE OPERATIONS 
    //================================================================

    public async Task DeleteStarAsync(Star star)
    {
        await InitializeAsync();

        //Remove constellation membership
        List<ConstellationStar> links = await database.Table<ConstellationStar>()
            .Where(cs => cs.StarId == star.StarId)
            .ToListAsync();

        foreach (ConstellationStar link in links)
            await database.DeleteAsync(link);

        //Remove orbiting planets and their moons
        List<Planet> planets = await GetPlanetsForStarAsync(star.StarId);
        foreach (Planet planet in planets)
            await DeletePlanetAsync(planet);

        //Delete the star itself
        await database.DeleteAsync(star);
    }

    public async Task DeletePlanetAsync(Planet planet)
    {
        await InitializeAsync();

        //Delete moons tied to planets
        List<Moon> moons = await GetMoonsForPlanetAsync(planet.PlanetId);
        foreach (Moon moon in moons)
            await database.DeleteAsync(moon);

        await database.DeleteAsync(planet);
    }

    //Delete singular moon
    public async Task DeleteMoonAsync(Moon moon)
    {
        await InitializeAsync();
        await database.DeleteAsync(moon);
    }

    //Delete AstroObject
    public async Task DeleteAstroObjectAsync(AstroObject astroObject)
    {
        await InitializeAsync();
        await database.DeleteAsync(astroObject);
    }


    // Update a user's administrator status
    public async Task<bool> UpdateUserAdminStatusAsync(int userId, bool isAdmin)
    {
        await InitializeAsync();

        UserAccount? user = await database.Table<UserAccount>()
            .Where(u => u.UserId == userId)
            .FirstOrDefaultAsync();

        if (user == null)
            return false;

        // The permanent admin account cannot be demoted.
        if (!isAdmin &&
            user.Username.Equals("admin", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        // Do not allow the last administrator to be demoted.
        if (!isAdmin)
        {
            int adminCount = await database.Table<UserAccount>()
                .Where(u => u.IsAdmin)
                .CountAsync();

            if (adminCount <= 1)
                return false;
        }

        user.IsAdmin = isAdmin;

        await database.UpdateAsync(user);

        return true;
    }

    // --------------------------------------------------
    // BOOKMARKING
    // --------------------------------------------------

    // Retrieve all bookmarks belonging to one user.
    public async Task<List<UserBookmark>> GetUserBookmarksAsync(int userId)
    {
        await InitializeAsync();

        return await database.Table<UserBookmark>()
            .Where(b => b.UserId == userId)
            .ToListAsync();
    }

    // Retrieve all bookmarks from all users.
    public async Task<List<UserBookmark>> GetAllBookmarksAsync()
    {
        await InitializeAsync();

        return await database.Table<UserBookmark>()
            .ToListAsync();
    }

    // Check whether a user has bookmarked an object.
    public async Task<bool> IsBookmarkedAsync(
        int userId, int objectId, string objectType)
    {
        await InitializeAsync();

        UserBookmark? bookmark = await database.Table<UserBookmark>()
            .Where(b => b.UserId == userId
                && b.ObjectId == objectId
                && b.ObjectType == objectType)
            .FirstOrDefaultAsync();

        return bookmark != null;
    }

    // Add a bookmark.
    public async Task<bool> AddBookmarkAsync(
        UserAccount user, int objectId, string objectType, string objectName)
    {
        await InitializeAsync();

        bool alreadyBookmarked = await IsBookmarkedAsync(
            user.UserId, objectId, objectType);

        if (alreadyBookmarked)
            return false;

        await database.InsertAsync(new UserBookmark
        {
            UserId = user.UserId,
            ObjectId = objectId,
            ObjectType = objectType
        });

        await SaveActivityLogAsync(
            user, "Bookmark", objectId, objectType, objectName);

        return true;
    }

    // Remove a bookmark.
    public async Task<bool> RemoveBookmarkAsync(
        UserAccount user, int objectId, string objectType, string objectName)
    {
        await InitializeAsync();

        UserBookmark? bookmark = await database.Table<UserBookmark>()
            .Where(b => b.UserId == user.UserId
                && b.ObjectId == objectId
                && b.ObjectType == objectType)
            .FirstOrDefaultAsync();

        if (bookmark == null)
            return false;

        await database.DeleteAsync(bookmark);

        await SaveActivityLogAsync(
            user, "Unbookmark", objectId, objectType, objectName);

        return true;
    }

    // --------------------------------------------------
    // ACTIVITY LOGGING
    // --------------------------------------------------

    // Save an activity record.
    private async Task SaveActivityLogAsync(
        UserAccount user,
        string action,
        int objectId,
        string objectType,
        string objectName)
    {
        await database.InsertAsync(new ActivityLog
        {
            UserId = user.UserId,
            Username = user.Username,
            Action = action,
            ObjectId = objectId,
            ObjectType = objectType,
            ObjectName = objectName,
            Timestamp = DateTime.UtcNow
        });
    }

    // Record an activity from another part of the application.
    public async Task LogActivityAsync(
        UserAccount user,
        string action,
        int objectId,
        string objectType,
        string objectName)
    {
        await InitializeAsync();

        await SaveActivityLogAsync(
            user, action, objectId, objectType, objectName);
    }

    // Retrieve the activity log.
    public async Task<List<ActivityLog>> GetActivityLogsAsync()
    {
        await InitializeAsync();

        return await database.Table<ActivityLog>()
            .OrderByDescending(a => a.Timestamp)
            .ToListAsync();
    }

    public async Task<Star?> GetStarByIdAsync(int starId)
    {
        await InitializeAsync();

        return await database.FindAsync<Star>(starId);
    }

    public async Task<AstroObject?> GetAstroObjectByIdAsync(int objectId)
    {
        await InitializeAsync();

        return await database.FindAsync<AstroObject>(objectId);
    }

}

[Table("SeedInfo")]
public class SeedInfo
{
    [PrimaryKey]
    public int Id { get; set; }

    public int Version { get; set; }
}

public class SQLiteColumnInfo
{
    [Column("name")]
    public string Name { get; set; } = "";
}
