using SQLite;

namespace StarCatalog.Models;

public class AstroObject
{
    [PrimaryKey, AutoIncrement]
    public int ObjectId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public double DistanceLy { get; set; }
    public string Details { get; set; } = string.Empty;
    [MaxLength(100)] public string ImageName { get; set; }
}
