using SQLite;

namespace StarCatalog.Models;

public class Planet
{
    [PrimaryKey, AutoIncrement]
    public int PlanetId { get; set; }

    public int StarId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public double DistanceFromStarAU { get; set; }
    public string Details { get; set; } = string.Empty;
}
