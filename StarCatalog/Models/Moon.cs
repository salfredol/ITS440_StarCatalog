
using SQLite;

namespace StarCatalog.Models;

public class Moon
{
    [PrimaryKey, AutoIncrement]
    public int MoonId { get; set; }
    public int PlanetId { get; set; }
    public string Name { get; set; } = string.Empty;
    public double? Mass { get; set; }
    public double? OrbitalDistance { get; set; }
    public double? RotationPeriod { get; set; }
    public double? SurfaceGravity { get; set; }
    [MaxLength(100)] public string ImageName { get; set; }
    public string Atmosphere { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
}
