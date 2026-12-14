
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
    public double? Mass { get; set; }
    public double? RotationPeriod { get; set; }
    public double? AverageTemperature { get; set; }
    public string Atmosphere { get; set; } = string.Empty;
    public int? NumberOfMoons { get; set; }
    [MaxLength(100)] public string ImageName { get; set; }
    public string Details { get; set; } = string.Empty;
}
