using SQLite;

namespace StarCatalog.Models;

public class Star
{
    [PrimaryKey, AutoIncrement]
    public int StarId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string SystemId { get; set; } = string.Empty;
    public double DistanceLy { get; set; }
    public string Type { get; set; } = string.Empty;
    public string SpectralClass { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    [MaxLength(100)] public string ImageName { get; set; }
}